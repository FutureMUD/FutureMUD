______     _                 ___  ____   _______
|  ___|   | |                |  \/  | | | |  _  \
| |_ _   _| |_ _   _ _ __ ___| .  . | | | | | | |
|  _| | | | __| | | | '__/ _ \ |\/| | | | | | | |
| | | |_| | |_| |_| | | |  __/ |  | | |_| | |/ /
\_|  \__,_|\__|\__,_|_|  \___\_|  |_/\___/|___/

FutureMUD | Engine and Database Seeder
======================================

The Database Seeder sets up your world in MySQL. The Engine (MudSharp) runs
the game. If you already have a world, skip to "Updating an existing game".

Before you start
----------------

* Download both archives for your server from https://futuremud.com/downloads
  Choose Windows x64, Linux x64 or Linux ARM64. Extract both into the same
  private, writable directory. Keep the executables next to each other.
* Install the .NET 11 Runtime for that operating system and architecture.
  Run "dotnet --list-runtimes" and check for Microsoft.NETCore.App 11.x.
* Create an empty database on MySQL Server 8.0 and a dedicated MySQL user.
  Give that user permission to create and change tables in this database.
  The seeder and engine both apply database migrations.
* Arrange an outgoing email service for account and system messages. Allow
  space for your growing database, logs and backups.

1. Create the world
-------------------

Open a terminal in the installation directory. On Windows, use PowerShell.

    Windows    .\DatabaseSeeder.exe

    Linux      chmod +x DatabaseSeeder MudSharp
               ./DatabaseSeeder

When prompted, enter your MySQL connection string on one line. Replace the
sample database, user and password with your own values.

    server=localhost;port=3306;database=myworld;uid=mud;password=REPLACE_ME

Start with Core. Keep the account name and password you choose for the
Producer account. These are your in-game administrator credentials. Follow
the seeder's prompts to complete the required packages and choose the
content you want. Check any missing prerequisites before starting the game.

Stock item catalogues are a separate, optional Item Seeder download. Run it
against your existing world after Core, Kickstart with Standard Item
Components, and Animal Seeder. It will list any further requirements.

2. Check the generated files
----------------------------

The seeder writes files beside the executables. Keep the startup and backup
scripts private. They can contain your database password in plain text.

Open Connection.config before starting the engine. The three lines contain
the listening address, TCP port and trusted proxy addresses, in that order.
The seeder writes 0.0.0.0 on the first line, which listens on all IPv4
interfaces. For a local test, use these three lines instead.

    127.0.0.1
    4000
    127.0.0.1,::1

Only trust proxies you control. If you run the Web MUD Client on the same
machine, its proxy can reach this loopback address. See the client's own
deployment guide for HTTPS and proxy setup before inviting players.

3. Start the game and sign in
------------------------------

Run the generated launcher from the installation directory.

    Windows    .\Start-MUD.bat
    Linux      ./Start-MUD.sh

Wait for the engine to finish loading. From a MUD client on the same
machine, connect to 127.0.0.1 on port 4000 (or the port you chose). Enter
the letter L at the main menu and sign in with your Producer account.

If the console closes immediately, run the launcher from a terminal and
read the first error. Check the runtime, the location of MudSharp, and
whether MySQL accepts your connection. If a connection is refused, check
the listening address and port in Connection.config.

Updating an existing game
-------------------------

Read the patch notes and back up the database, configuration and launcher
before updating. Check that you can restore them. A new engine may migrate
the database on startup.

To preview an engine update, run the supplied script in the game directory.

    Windows    .\Update-FutureMUD.ps1 -Product engine -Check
    Linux      python3 update-futuremud.py --product engine --check

To install it, shut down the game cleanly, stop the launcher and run the
same command without -Check or --check. Then start the launcher again.
Both launchers copy staged updates from Binaries when it contains the
engine executable. Check there if an older version keeps reappearing.

You can rerun the Database Seeder to add supported content. Check the
target database first. Each run rewrites Connection.config, so keep a copy
and restore your network settings before restarting. Review any custom
launcher that the seeder reports it has preserved.

Help and reference
------------------

Setup guide    https://futuremud.com/getting-started
Patch notes    https://futuremud.com/patch-notes
Licence        https://futuremud.com/license
Community      https://discord.gg/fyKnckr4PG

When asking for help, include the operating system, product versions and
the first error. Remove connection strings, passwords and tokens from
logs and screenshots before sharing them.
