#!/usr/bin/env python3
"""Generates the native Linux Mods Manager's theme dictionaries.

    python3 tools/linux/gen-themes.py <Avalonia.Themes.Fluent/Accents folder of the Avalonia version in use>

Writes OpenKh.Tools.ModsManager.Avalonia/Themes/<Theme>.axaml (the app's colour tokens) and, for the Gruvbox themes,
Themes/Fluent/<Theme>.axaml: every brush key of Fluent's BaseResources.xaml and FluentControlResources.xaml (light or
dark section) redefined from the theme's palette. Fluent resolves its brushes and per-control aliases with
StaticResource and keeps the first instance, so a palette cannot be swapped at run time; brushes defined in the
application's resources win over Fluent's and are swapped with the theme. Accent brushes stay DynamicResource.

The Accents folder comes from https://github.com/AvaloniaUI/Avalonia (src/Avalonia.Themes.Fluent/Accents, MIT), at the
tag of the Avalonia package version (12.1.6 when written), e.g.:
    for f in BaseResources.xaml FluentControlResources.xaml; do
      gh api "repos/AvaloniaUI/Avalonia/contents/src/Avalonia.Themes.Fluent/Accents/$f?ref=12.1.6" --jq .content | base64 -d > "$dir/$f"
    done
Re-run it after an Avalonia upgrade.
"""
import colorsys
import os
import re
import sys
import xml.etree.ElementTree as ET

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "..", "OpenKh.Tools.ModsManager.Avalonia", "Themes")
X = "{http://schemas.microsoft.com/winfx/2006/xaml}"

TOKENS = ["Bg0h", "Bg0", "Bg1", "Bg2", "Bg3", "Fg", "Fg4", "Gray", "Accent", "AccentForeground", "On", "Info",
          "Warning", "Error", "Link", "Tag"]

THEMES = {
    # Official Gruvbox values (https://github.com/morhetz/gruvbox).
    "GruvboxDark": (True, dict(Bg0h="#1d2021", Bg0="#282828", Bg1="#3c3836", Bg2="#504945", Bg3="#665c54",
                               Fg="#ebdbb2", Fg4="#a89984", Gray="#928374", Accent="#fabd2f", AccentForeground="#1d2021",
                               On="#b8bb26", Info="#83a598", Warning="#fe8019", Error="#fb4934", Link="#83a598",
                               Tag="#8ec07c")),
    "GruvboxDarkHard": (True, dict(Bg0h="#141617", Bg0="#1d2021", Bg1="#32302f", Bg2="#3c3836", Bg3="#504945",
                                   Fg="#fbf1c7", Fg4="#bdae93", Gray="#928374", Accent="#fe8019",
                                   AccentForeground="#1d2021", On="#b8bb26", Info="#83a598", Warning="#fabd2f",
                                   Error="#fb4934", Link="#83a598", Tag="#83a598")),
    "GruvboxLight": (False, dict(Bg0h="#f9f5d7", Bg0="#fbf1c7", Bg1="#ebdbb2", Bg2="#d5c4a1", Bg3="#bdae93",
                                 Fg="#3c3836", Fg4="#7c6f64", Gray="#928374", Accent="#b57614",
                                 AccentForeground="#fbf1c7", On="#79740e", Info="#076678", Warning="#af3a03",
                                 Error="#9d0006", Link="#076678", Tag="#427b58")),
    # Plain themes: tokens close to Fluent's own colours; Fluent keeps its palette and blue accent.
    "Dark": (True, dict(Bg0h="#1c1c1c", Bg0="#202020", Bg1="#2d2d2d", Bg2="#3a3a3a", Bg3="#4a4a4a", Fg="#ffffff",
                        Fg4="#c5c5c5", Gray="#8a8a8a", Accent="#0078d4", AccentForeground="#ffffff", On="#4cc2ff",
                        Info="#569cd6", Warning="#fce100", Error="#ff99a4", Link="#99ebff", Tag="#4cc2ff")),
    "Light": (False, dict(Bg0h="#f3f3f3", Bg0="#ffffff", Bg1="#ebebeb", Bg2="#dcdcdc", Bg3="#c8c8c8", Fg="#1a1a1a",
                          Fg4="#5d5d5d", Gray="#8a8a8a", Accent="#0078d4", AccentForeground="#ffffff", On="#0f7b0f",
                          Info="#005fb8", Warning="#9d5d00", Error="#c42b1c", Link="#005fb8", Tag="#005fb8")),
}


def alpha(hexc, a):
    return "#%02x%s" % (a, hexc[1:])


def shade(hexc, factor):
    """Lighter (factor > 0) or darker (factor < 0) in HLS lightness, for the accent's six shades."""
    r, g, b = (int(hexc[i:i + 2], 16) / 255 for i in (1, 3, 5))
    h, l, s = colorsys.rgb_to_hls(r, g, b)
    l = max(0.0, min(1.0, l + factor))
    r, g, b = colorsys.hls_to_rgb(h, l, s)
    return "#%02x%02x%02x" % (round(r * 255), round(g * 255), round(b * 255))


def fluent_colors(c):
    """Fluent's System*Color keys from the theme's tokens."""
    bg, fg, low = c["Bg0"], c["Fg"], c["Bg0h"]
    return {
        "SystemRegionColor": bg,
        "SystemAltHighColor": bg, "SystemAltMediumHighColor": alpha(bg, 0xcc), "SystemAltMediumColor": alpha(bg, 0x99),
        "SystemAltMediumLowColor": alpha(bg, 0x66), "SystemAltLowColor": alpha(bg, 0x33),
        "SystemBaseHighColor": fg, "SystemBaseMediumHighColor": alpha(fg, 0xcc), "SystemBaseMediumColor": alpha(fg, 0x99),
        "SystemBaseMediumLowColor": alpha(fg, 0x66), "SystemBaseLowColor": alpha(fg, 0x33),
        "SystemChromeAltLowColor": fg, "SystemChromeBlackHighColor": low, "SystemChromeBlackLowColor": alpha(low, 0x33),
        "SystemChromeBlackMediumColor": alpha(low, 0xcc), "SystemChromeBlackMediumLowColor": alpha(low, 0x66),
        "SystemChromeDisabledHighColor": c["Bg2"], "SystemChromeDisabledLowColor": c["Gray"],
        "SystemChromeGrayColor": c["Gray"], "SystemChromeHighColor": c["Bg3"], "SystemChromeLowColor": low,
        "SystemChromeMediumColor": c["Bg1"], "SystemChromeMediumLowColor": c["Bg1"], "SystemChromeWhiteColor": fg,
        "SystemListLowColor": alpha(c["Bg2"], 0x80), "SystemListMediumColor": c["Bg2"],
        "SystemRevealListLowColor": alpha(c["Bg2"], 0x80), "SystemRevealListMediumColor": c["Bg2"],
        "SystemErrorTextColor": c["Error"],
        "HyperlinkVisitedColor": c["Link"],
    }


def accent_colors(accent, dark):
    step = 0.08 if dark else -0.08
    return {
        "SystemAccentColor": accent,
        "SystemAccentColorLight1": shade(accent, step), "SystemAccentColorLight2": shade(accent, 2 * step),
        "SystemAccentColorLight3": shade(accent, 3 * step),
        "SystemAccentColorDark1": shade(accent, -step), "SystemAccentColorDark2": shade(accent, -2 * step),
        "SystemAccentColorDark3": shade(accent, -3 * step),
    }


def app_overrides(c):
    """Fluent keys the app sets itself in the Gruvbox themes (the switch's "on" is the theme's green)."""
    on = c["On"]
    return {
        "ToggleSwitchFillOn": on, "ToggleSwitchFillOnPointerOver": alpha(on, 0xd9), "ToggleSwitchFillOnPressed": alpha(on, 0xb3),
        "ToggleSwitchStrokeOn": on, "ToggleSwitchKnobFillOn": c["Bg0h"], "ToggleSwitchKnobFillOnPointerOver": c["Bg0h"],
        "ToggleSwitchKnobFillOnPressed": c["Bg0h"],
    }


def section(path, dark):
    """The light ("Default") or "Dark" theme dictionary of a Fluent resource file."""
    root = ET.parse(path).getroot()
    for td in root.iter():
        if td.tag.endswith("ThemeDictionaries"):
            for d in td:
                if d.get(X + "Key") == ("Dark" if dark else "Default"):
                    return d
    raise SystemExit(f"no theme section in {path}")


def overrides(fluent_dir, dark, colors, fixed):
    brushes, aliases = {}, {}
    for name in ("BaseResources.xaml", "FluentControlResources.xaml"):
        for e in section(os.path.join(fluent_dir, name), dark):
            key, tag = e.get(X + "Key"), e.tag.split("}")[-1]
            if tag == "SolidColorBrush":
                brushes[key] = (e.get("Color"), e.get("Opacity"))
            elif tag == "StaticResource":
                aliases[key] = e.get("ResourceKey")

    def resolve_alias(key, seen=()):
        target = aliases.get(key)
        if target in brushes:
            return brushes[target]
        if target in aliases and target not in seen:
            return resolve_alias(target, seen + (key,))
        return None

    def color_attr(expr):
        m = re.fullmatch(r"\{StaticResource (\w+)\}", expr or "")
        if m:
            return colors.get(m.group(1))  # None: a key the palette does not define (left to Fluent)
        return expr  # literal colour or {DynamicResource SystemAccentColor...}

    out = []
    for key in list(brushes) + [k for k in aliases if k not in brushes]:
        definition = brushes.get(key) or resolve_alias(key)
        if definition is None:
            continue
        color = fixed.get(key) or color_attr(definition[0])
        if color is None:
            continue
        opacity = f' Opacity="{definition[1]}"' if definition[1] else ""
        out.append(f'  <SolidColorBrush x:Key="{key}" Color="{color}"{opacity} />')
    return out


def write(path, lines):
    with open(path, "w") as f:
        f.write("\n".join(lines) + "\n")


def main():
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    fluent_dir = sys.argv[1]
    os.makedirs(os.path.join(OUT, "Fluent"), exist_ok=True)
    head = ['<ResourceDictionary xmlns="https://github.com/avaloniaui"',
            '                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">',
            '  <!-- Generated by tools/linux/gen-themes.py; edit the script, not this file. -->']
    for name, (dark, c) in THEMES.items():
        gruvbox = name.startswith("Gruvbox")
        lines = list(head)
        if gruvbox:
            lines += ['  <ResourceDictionary.MergedDictionaries>',
                      f'    <ResourceInclude Source="avares://openkh-mods-manager/Themes/Fluent/{name}.axaml" />',
                      '  </ResourceDictionary.MergedDictionaries>']
        lines += [f'  <Color x:Key="{k}Color">{c[k]}</Color>' for k in TOKENS]
        lines += [f'  <SolidColorBrush x:Key="{k}Brush" Color="{{StaticResource {k}Color}}" />' for k in TOKENS]
        lines.append("</ResourceDictionary>")
        write(os.path.join(OUT, name + ".axaml"), lines)
        if gruvbox:
            colors = fluent_colors(c)
            accents = accent_colors(c["Accent"], dark)
            fl = list(head)
            fl += [f'  <Color x:Key="{k}">{v}</Color>' for k, v in {**colors, **accents}.items()]
            fl += overrides(fluent_dir, dark, colors, app_overrides(c))
            fl.append("</ResourceDictionary>")
            write(os.path.join(OUT, "Fluent", name + ".axaml"), fl)


if __name__ == "__main__":
    main()
