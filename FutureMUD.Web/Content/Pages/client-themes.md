---
title: Customise your Web MUD Client theme
summary: Give your game a title, colours and artwork. Try the design in your browser first, then make it the default for everyone if you run the site.
---

## Try a theme in your browser

Open **Settings → Appearance** in Web MUD Client 1.4.0 or later. The preview shows the header and a line of game text. You can try this example without any artwork.

- Choose **Harbour** for a blue-grey background, then set **Accent colour** to a warm gold such as `#FFC878`. Pick the profile first because changing it resets the accent.
- Enter **Port Meridian** as the title and **West Quay** as the tagline. Choose **Serif** for a traditional heading or **Sans serif** for a simpler one.
- Select **Save** and check the title in your browser tab. Reopen the site in the same browser to see your saved theme. **Cancel** or Escape discards unsaved changes.

Other profiles include **Aurora**, **Ember**, **Gilt**, **Moonlight** and **Contrast**. The profile colours the controls and plain text. The game still chooses the colours of ANSI text, so check a busy room description and a coloured prompt before settling on a palette.

## Add artwork that works on a phone

Use **Choose banner** for a landscape image and **Choose icon** for a square emblem. The picker accepts PNG, JPEG and WebP files up to 8 MiB each. It scales the longest edge to at most 1,600 pixels for a banner and 192 pixels for an icon. The images stay in this browser.

- For a panorama, keep the main subject near the centre-right and leave space on the left for the title. Move **Banner position** towards 0% to show more sky or 100% to show more foreground.
- For artwork that needs all four edges, select **Show full scene**. This disables the crop slider. Check the result in a narrow window as well as on a desktop.
- For more reading space, select **Hide banner**. Your saved picture is still there when you turn the banner back on.

To discard personal theme changes, select **Use site appearance**, then **Save**. This keeps aliases, hotkeys and other preferences. **Reset all** also clears those preferences. Browser settings are local to the site and browser profile. Keep your original artwork if you plan to use it elsewhere.

## Set the default for a whole game

Site operators can set the same look without rebuilding the client. The browser reads `appsettings.json` from the published web root. This file and its artwork are public. Keep passwords, keys and private server configuration out of them.

First back up the browser settings and the `custom` folder outside the public web root. For a managed installation, work in the persistent folder so future upgrades keep your theme.

- Windows uses `%ProgramData%\FutureMUD\MudClient\web\` by default.
- Linux uses `/etc/mudclient/web/` by default.
- For a standalone site, work directly in its published `wwwroot` folder.

Place your images in `custom` alongside the existing stylesheet. This example uses `custom/harbour.jpg` and `custom/anchor.png`. Use your actual filenames, including capitalisation. Omit either image setting if you have no image for it.

Merge the following **ClientBranding** section into the existing browser settings. Keep the rest of the file, including **WebSocketServer**, unchanged. If the section already exists, edit it in place.

```json
{
  "ClientBranding": {
    "Title": "Port Meridian",
    "Tagline": "West Quay",
    "AboutText": "A city at the edge of the sea.",
    "TitleStyle": "Serif",
    "Profile": "Harbour",
    "Accent": "#FFC878",
    "IconUrl": "custom/anchor.png",
    "BannerUrl": "custom/harbour.jpg",
    "BannerPosition": 65,
    "FitBanner": false
  }
}
```

Use `Sans` or `Serif` for the title. Set `FitBanner` to `true` to show the full scene and ignore `BannerPosition`. For finer control, override `Background`, `Surface`, `Text` or `Accent` with six-digit hex colours. Omit any of these to use the profile value. Use a dark background and light text to keep the transcript readable.

On a managed installation, copy the updated browser settings and artwork into the active `web/wwwroot` folder under your installation directory. Keep the same relative paths. If your server serves precompressed copies of the settings, refresh those copies too. For additional styling, the client loads `custom/custom.css` last.

## Check the result

- **The old theme still appears.** Hard refresh and check in a private window. If that works, choose **Use site appearance** and **Save** in your usual browser. If both windows show the old theme, check the active copy of the settings and any server cache.
- **An image is missing.** Check that the relative path opens from the client site, that the filename matches exactly and that **Hide banner** is off.
- **A personal image will not save.** Try a smaller image or a more compressed JPEG or WebP. The browser needs room to store the encoded copy even when the original is under 8 MiB.
- **You want the previous site theme back.** Restore the saved branding section and artwork to both the persistent and active folders. Keep any connection settings changed since the backup.

Find the current [Web MUD Client download](/downloads) and the deployment instructions included in its ZIP.
