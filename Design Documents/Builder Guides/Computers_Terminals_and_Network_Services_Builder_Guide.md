---
slug: computers-terminals-and-network-services
category: Technology
summary: Build an employee dispatch console that broadcasts live train running information to platform screens, operates a boarding lamp and hosts station files, mail and notices.
---

# Computers, terminals and network services

FutureMUD lets you build computer networks that characters can use as part of their world. A character sits down at a terminal to work on a particular machine. That machine might keep a private journal, offer a town's mail service to other computers, or take input from an operator and light a lamp in another room. Where you put the equipment, how you power it and what you connect to it determine what characters can do.

## What belongs to what

A **host** is the computer. It runs programs and has storage of its own. A **terminal** is the character's way into that host. Two consoles plugged into the same host see the same host files. Two desks with a host apiece have independent files, even if you built them from identical item prototypes. A removable drive gives files and programs another home: a clerk can take that copy to a different machine by carrying the drive there.

A **network** connects those independent hosts. An **application** runs on the machine a character is using. A **service** is something another host makes available over the network. For example, a reader opens FileManager on their local desk to read a file published by a library computer. The librarian controls the original on the library host. A reader who copies the file to their desk can keep reading when the connection goes down, but later edits to the original reach them only when they fetch it again. Decide separately who can reach a host and who can use each service: a published file can have anonymous readers, while hosted boards require a network account.

Terminals and **automation** give a computer two ways to interact with the world. At a terminal, a person supplies input and reads the response. With automation, a device supplies or acts on a signal. For example, a dispatcher can change a control file, a file-driven signal generator turns its value into a number, and a wired lamp lights when the value crosses its threshold. In the other direction, a running program can wait for a signal source on its host and write a record when it fires. Choose what the software should observe or control and build the physical connection for it. Cameras and monitors use media connections to carry pictures and sound. [Automation systems](Automation_Systems_Builder_Guide.md)

## Electricity and telecommunications

**Electricity brings the equipment to life.** A standalone workstation needs a powered host and a powered terminal connected to it. The host can run its own programs and read its own files with no telecom connection. In a building served by an electrical grid, a hardwired supply can draw from that grid for the host and its attached peripherals. Size the supply for all the devices drawing from it at once. A desk outside municipal coverage can use a suitable local power source.

**Telecommunications carries traffic between hosts.** For a wired installation, extend the telecom grid to the equipment rooms, connect a powered adapter to each host and give each adapter a path to the exchange. Endpoints also need a route in common, such as the public route or a named subnet on that exchange. A wireless installation reaches the exchange through a tower covering the modem's location. The electrical grid and the telecom grid have separate coverage and assignments. Extending one into a building leaves the other to be arranged. [Electrical and telecommunications grids](Electrical_and_Telecom_Grid_Builder_Guide.md)

A useful design question is what should still work after a link goes down. A powered terminal can still reach files on its connected host. A second host's mailbox needs a working data route. A locally wired lamp can keep responding to its signal source while both desks are offline from the network.

## Choose the item types

Build the objects characters will see and handle: the cabinet in the machine room, the console on the desk, the drive a clerk can pocket. Give each item its behaviour by adding the appropriate **component** to its item prototype. The names below are builder component types you can look up with `comp typehelp <type>`. Host, terminal and detachable peripherals are separate items joined through the host's corresponding ports. A hardwired power supply or a file-driven control can share the host item. [Item authoring guide](Item_Authoring_Guidelines.md)

| What you want to build | Component types to use | How the parts fit |
| --- | --- | --- |
| A local workstation | `ComputerHost`, `ComputerTerminal` | Connect the console to a terminal port on the host and power both. Built-in applications and internal storage come with the host. This is enough for local use. |
| A removable drive | `ComputerStorage` | Connect it to a storage port. Choose its capacity in bytes and put the files or programs that should travel on the drive itself. |
| Plug-in power | `PowerSupply`, `Connectable`, `ElectricGridOutlet` | Give the appliance a supply and a compatible powered plug. Once a wall outlet is on the grid, a player can plug in any appliance that fits. |
| Power for a fixed installation | `GridPowerSupply` | Add it to the host item and assign it to an electrical grid in that room. When building the grid from scratch, use an `ElectricGridCreator`, a power source and an `ElectricGridFeeder`. |
| A wired network | `NetworkAdapter`, optionally `NetworkSwitch` | Connect an adapter to a network port on each host. Assign the adapter directly to the telecom grid or uplink it to a powered switch assigned to that grid. A switch is useful when several adapters should share an uplink. |
| A telephone exchange | `TelecommunicationsGridCreator`, `TelecommunicationsGridFeeder` | Reuse the existing telecom grid where available. For a new exchange, the creator establishes the grid and the feeder takes electrical power for its telephone equipment. Computer data endpoints use adapters. Handsets and telephone jacks are for voice service. |
| A wireless workstation | `WirelessModem`, `CellPhoneTower` | Connect the modem to the host's network port and provide power. An operational tower attached to a telecom grid must cover the modem's location. |
| A computer that controls equipment | `FileSignalGenerator`, `SignalCable`, `SignalLight` | Put the generator on the host to expose its control file. Route a cable to a lamp for an indicator in another room. Use a `Microcontroller` when the output should depend on several inputs or a custom rule. |
| A computer that handles pictures or sound | `ComputerMediaInterface`, with devices such as `Camera` and `MediaMonitor` | Fit the interface to the host and connect the camera or display to a compatible media port. Use the Media application for recording or playback. |

The [Reedbank station walkthrough](#build-reedbank-station) connects an employee console to two platform screens. It covers [writing and broadcasting a bulletin](#write-the-running-bulletin-and-put-it-on-both-screens), [the boarding lamp](#wire-a-platform-lamp-to-dispatch) and [staff network services](#file-transfer-boards-and-mail-for-employees).

## Using a terminal and choosing the software owner

* At the game prompt, `programming terminal connect <terminal>` opens a session. `programming terminal status` identifies its host and selected owner. Use `programming terminal owner host` or `programming terminal owner <mounted-storage>` **before** creating a program. Outside a session, the same authoring commands use the character's private workspace. That workspace has no physical host signals or file system.
* At a connected terminal, `programming apps` lists the built-in applications. Open one with `programming app <name>`, use `type help` for its commands, and `type exit` to leave the interactive app. FileManager's `type owners` and `type use <target>` select the **file target inside that application**. Use `programming terminal disconnect` when leaving the desk.
* `programming new function` creates a calculation that finishes during its call. A `program` can instead retain a process and wait for input, time or a signal. Both compile in a restricted FutureProg language. Numbers, text, booleans, game date-times, time spans and collections support ordinary decisions and formatting. Use `programming help` to find the permitted functions and statements. A character, room lookup or global world prog belongs in a world-building workflow. See the [FutureProg builder guide](FutureProg_Builder_Guide.md) for the language basics.
* Authoring a program on a host or drive makes it available on that **live item**. A second item loaded from the same prototype has its own contents. FileManager copies files. To put the same executable on a different host, author its source on that owner and compile it there, or take the drive holding it to the other machine. Applications such as Directory, FileManager and Boards are supplied by the host.

For an overview of a machine, `programming app SysMon` prints a one-off report of its power, storage, terminals, adapters and processes. Directory is the interactive map of reachable machines and their services. FileManager and FTP work with files, Mail and Boards carry messages, and Media handles recording and playback. Messenger is listed in the catalogue but has no runnable client.

For a controller embedded in equipment, use `programming item <item> input add <variable> <source>` and `programming item <item> logic`. A controller recomputes its output as its bound inputs change. A host program is a better fit for an operator typing a timetable or for an operation that deliberately waits. The [automation guide](Automation_Systems_Builder_Guide.md) covers mounting and wiring controllers.

## Build Reedbank station

Build a staff-only dispatch office with an east exit onto the platform at Reedbank. A dispatcher checks the train's running status and types a bulletin once. The office host keeps the wording and publishes it as a video frame. A receiver on the platform subscribes to that feed and a splitter drives two passenger screens. Passengers use `look clockscreen` or `look gatescreen` to see the same update. Only staff use a keyboard.

The station has two independent circuits. The telecom link carries destination, revised departure time and platform as **text on a screen**. A numeric cable operates the **boarding lamp**. Staff can arm a small program to announce boarding on the screens when the lamp signal goes high. For the operating timetable, check `transit departures Market` at the bound platform or `transit status "Marketbound Local"` for the named service. Dispatch supplies the wording in this example. [Vehicles, routes and scheduled transit](Vehicles_Routes_and_Scheduled_Transit_Builder_Guide.md)

Before building, check `show staticconfig ProgrammingCommandEnabled` and `show staticconfig ElectricalCommandEnabled`. The first governs both `programming` and `type`. The second governs installation and wiring through `electrical`. A builder supplies the item prototypes, power outlets and network service in the two rooms. Once those are in place, a player can install the station equipment and put both screens on air. For the optional boarding lamp, the player may also need the configured electrical tool, trait and access to the service housing.

### 1. Make the equipment

Reuse Current components and prototypes where they fit. For a new component, use `comp typehelp <type>`, `comp edit new <type>`, `comp set name <unique-name>` and `comp set desc <description>`, then apply its settings below. Submit with `comp edit submit`. A reviewer uses `comp review <id>` and `accept edit <comment>`. For each physical item use `item edit new`, describe it, set material, size and weight, and `item set add <current-component-id>` for each part. Set the distinctive item keywords shown below, submit, review and `item load <current-item-prototype-id>`. Place the items in their intended rooms. [Item authoring guide](Item_Authoring_Guidelines.md)

| Live item keywords | Component types and example settings |
| --- | --- |
| `panel`, `plantfeed`, `plantgen` | Electrical grid creator (`ElectricGridCreator`), electrical feeder (`ElectricGridFeeder`), and a generator item with **both** `UnlimitedGenerator` at 2,000 W and `PowerSocket`. The feeder's powered plug must fit the socket. |
| `exchange`, `exchangefeed`, `exchangegen` | `TelecommunicationsGridCreator` with an unused `prefix` such as 735 and `digits 4`. Separate `TelecommunicationsGridFeeder` and a second generator/socket like the first. The exchange can also supply telephone lines if the station adds voice service. |
| `officeoutlet`, `platformoutlet`, `gateoutlet` | Three `ElectricGridOutlet` fixtures, each with two matching powered sockets. Place the first in dispatch and the other two on the platform. |
| `officeswitch`, `platformswitch` | One `NetworkSwitch` per room. Give each a `PowerSupply` and the appliance plug described below. Each switch needs at least one free adapter port. |
| `dispatchhost`, `platformhost` | Put `ComputerHost` first on each, then `ComputerMediaInterface`, `PowerSupply` and the appliance plug. On each host set `watts 100`, `capacity 131072`, `terminalports 1`, `networkports 1` and `storageports 1`. Fit **dispatchhost** with the boarding control below. |
| Office and platform media interfaces | Use the same standard `ComputerMediaInterface` on both hosts. Its defaults carry video and audio, name the ports `media-in` and `media-out`, and enable reception from sources on the same item. The dispatcher publishes a feed and the platform subscribes to it. These are roles players give the two machines at their consoles. |
| `dispatchdesk`, `serviceconsole` | `ComputerTerminal`, 40 W each. The first stays in dispatch. Staff take the second to the platform to commission the receiver and bring it back inside afterwards. |
| `dispatchnet`, `platformnet` | `NetworkAdapter` items at 20 W. Keep public routing enabled for this example. Read the actual addresses in Directory. |
| `clockscreen`, `gatescreen`, `splitter` | Two `MediaMonitor` items on the platform, one under the clock and one at the gate. Give each `PowerSupply`, the appliance plug and a video monitor with `watts 35`. Make a separate passive `MediaSplitter` with `capabilities video` and `ports 2`. Give the screens descriptions that tell passengers where to look. |
| `shiftdrive` | `ComputerStorage`, `comp set capacity 65536` bytes, for the dispatch host's removable drive. It needs a storage port. |
| Boarding control, cable and lamp | Put a `FileSignalGenerator` named **BoardingFlag** on the dispatch host. Set `filename boarding.txt`, `initial 0` and `watts 10`. Keep the file private. Make a separate `SignalCable` component named **BoardingCable** and put it on an item with keyword `boardwire`. Make a `SignalLight` component named **BoardingLamp** on an item called `boardlamp`. Set its `source BoardingCable`, `threshold 0.5` and `illumination 10`. Leave it in above-threshold mode. |

Component settings in the table follow `comp set`. For the powered machines in this fixed-load example set `comp set discount 0` so quality leaves the stated draws unchanged. For the appliance plug, make one reusable `Connectable` component with `comp set connection add male <outlet-type> true`. Use the type name from the wall outlet and add this plug to each host, switch and screen. Each host supply serves its computer, media interface, attached peripherals and any boarding control. Size the plant for both hosts, the two switches and both screens running together. The removable drive is passive.

### 2. Give both rooms power and exchange coverage

If the rooms already have live outlets and powered network switches on the same exchange, go straight to [wiring the station](#3-wire-the-dispatch-console-and-platform-screens). To provide those utilities as a builder, load the grid creators in dispatch. Use `grid audit` to identify the **two** new grids. If the building already has electrical and telecom service, use the existing IDs and start at the first uncovered room. The angle brackets in the following commands stand for IDs or names from your game.

```text
grid connect plantfeed <electric-id>
connect plantfeed plantgen
switch plantgen on
grid connect exchangefeed <telecom-id>
connect exchangefeed exchangegen
switch exchangegen on
grid expand <electric-id> east
grid expand <telecom-id> east
grid status <electric-id>
grid status <telecom-id>
grid connect officeoutlet <electric-id>
grid connect officeswitch <telecom-id>
connect officeswitch officeoutlet
switch officeswitch on
east
grid connect platformoutlet <electric-id>
grid connect gateoutlet <electric-id>
grid connect platformswitch <telecom-id>
connect platformswitch platformoutlet
switch platformswitch on
```

The electrical feeder brings watts onto the first grid. The telecom feeder takes power from its socket to run the exchange. Extending coverage makes the room eligible to connect equipment. Here the fixtures hold the grid assignments. Leave one power socket and a switch port free in dispatch. On the platform leave three power sockets and a switch port free. A handset, telephone number and telephone jack are optional additions for voice calls. [Electrical and telecommunications grid guide](Electrical_and_Telecom_Grid_Builder_Guide.md)

### 3. Wire the dispatch console and platform screens

Start in dispatch with the loose gear. As a player, plug the host into the wall, connect its peripherals and plug the adapter's uplink into the office switch. The switch supplies the route to the exchange. Use `connect` for these plugs and media leads, `programming` at the console, and `electrical` for the optional boarding control wiring.

```text
connect dispatchhost officeoutlet
connect dispatchdesk dispatchhost
connect shiftdrive dispatchhost
connect dispatchnet dispatchhost
connect dispatchnet officeswitch
switch dispatchhost on
switch dispatchdesk on
switch dispatchnet on
```

The dispatcher will use the interface's `media-out` for text frames. Its `media-in` picks up that same output locally because sibling sources are enabled and the input is unbound. Leave the input free of camera or cable bindings. From the dispatch console, switch on the local Media service and publish that input under the feed name `running`. Anyone who can use a terminal on this host can manage its feed, so keep the dispatch console in the staff office.

```text
programming terminal connect dispatchdesk
programming media service on
programming app Media
type inputs
type outputs
type publish media-in as running public
type feeds
type exit
programming terminal disconnect
east
```

On the platform, use the receiver's network port for its adapter and its media output for the splitter. Connect both screens to the splitter before joining it to the receiver. With two downstream ports occupied, the splitter's remaining port is its input. The receiver, adapter and both monitors need power. The splitter is passive.

```text
connect platformhost platformoutlet
connect clockscreen gateoutlet
connect gatescreen gateoutlet
connect platformnet platformhost
connect platformnet platformswitch
connect serviceconsole platformhost
connect clockscreen splitter
connect gatescreen splitter
connect splitter platformhost
switch platformhost on
switch platformnet on
switch serviceconsole on
switch clockscreen on
switch gatescreen on
programming terminal connect serviceconsole
programming app Directory
type hosts
type services <dispatch-address>
type exit
programming app Media
type outputs
type subscribe <dispatch-address>/running to media-out save platform-running
type feeds
type exit
programming terminal disconnect
disconnect serviceconsole platformhost
```

Use the dispatch **canonical address** reported by Directory for `<dispatch-address>`. If your equipment has custom port names, use the input and output names listed by its Media app in the commands and programs below. The receiver needs a route to that address and dispatch must advertise Media. The saved subscription belongs to the receiver. Return the service console to the staff office once the subscription is in place. If players can bring their own terminals, control physical access to the receiver and its free terminal port as well. A passenger arriving later can read the latest received frame without logging in, opening an app or watching for the moment it was sent. The displays get their first frame when dispatch issues a bulletin.

**Portable layout.** In a building with cellular coverage, a player can replace each adapter with a `WirelessModem`. For example, `connect dispatchmodem dispatchhost` and `switch dispatchmodem on` at the office. Fit the platform host the same way. Both modems need a route in common through operational towers. A generator with matching powered sockets can supply the computers and monitors wherever there are no wall outlets. The same programs, feed subscription and screen wiring work with either layout.

For a staff-only adapter, `comp set public` **toggles** public routing. Inspect its setting and use `comp set subnet railway` on participating adapters for a private route on that exchange. For a visiting staff desk, an admin on a reachable gateway can run `programming network vpn add railway`. Give the destination adapter membership with `comp set vpn add railway`. In Directory, `type gateways` and `type tunnel connect <gateway> <user@domain> <password> railway` let a staff member use the gateway's route for that terminal session. `type routes` shows the result. A tunnel still requires a working route to the gateway and a valid network account. It does not log the user into individual applications.

## Write the running bulletin and put it on both screens

### Issue a service update from dispatch

At the employee console, connect to the dispatch host, make it the software owner and start a program. `programming set source` opens the multiline editor. Paste only the source, save it, then compile at the game prompt.

```text
programming terminal connect dispatchdesk
programming terminal owner host
programming new program PostRunning
programming set return boolean
programming set source
```

```futureprog
writeterminal("Enter the train, expected time, platform and status:")
var bulletin = userinput()
if (@bulletin == "")
    writeterminal("No update issued.")
    return false
end if
if (writefile("running.txt", @bulletin) == false)
    writeterminal("Could not save the bulletin. Check dispatch storage.")
    return false
end if
if (writemediaframe("media-out", @bulletin))
    return writeterminal("Bulletin issued to the running feed.")
end if
writeterminal("Bulletin saved. Check the video output, then reissue.")
return false
```

```text
programming compile PostRunning
programming execute PostRunning
type 08:10 Market Local | Expected 08:25 | Platform 1 | Delayed. Updated 08:03.
```

The employee sees the confirmation on the terminal. A passenger who looks at either platform screen sees the train, revised time, platform and status. The post time is useful when reading a display during an interruption. To change the notice, execute `PostRunning` again. A frame replaces the previous display. Multiple service rows can be prepared as a multiline text file in FileManager and broadcast together with the program below.

`WriteTerminal` speaks to the current operator. `WriteMediaFrame(output, text)` emits a video frame through the host's named output. It accepts plain text up to 4,096 characters, including line breaks. A true result confirms the **local output** accepted the frame. It cannot confirm that either remote screen received it. The host file keeps the operator's wording independently of feed delivery.

### Reissue the last bulletin after an interruption

On the dispatch host create `programming new program ReissueRunning`, set its return type to `boolean`, and enter this source:

```futureprog
if (fileexists("running.txt"))
    return writemediaframe("media-out", readfile("running.txt"))
end if
return false
```

Run `programming compile ReissueRunning`. A saved subscription reconnects when the route and powered equipment are available. It carries new frames. If a technician replaces a monitor or the platform misses a bulletin during an outage, the dispatcher uses `programming execute ReissueRunning` to send the current file again. There is no need to recreate the subscription or retype the news.

## Wire a platform lamp to dispatch

The dispatcher sets a control file to 1 when boarding opens and to 0 when it closes. The attached generator emits that number. A cable takes it east to the lamp at the boarding gate. The same signal can release a prepared boarding notice to both passenger screens. Staff can still operate the lamp during a data outage.

1. Start in dispatch with the powered host fitted with **BoardingFlag**, the loose `boardwire` in the office, and the lamp already on the platform. `electrical dispatchhost` lists the source. `programming item dispatchhost file` shows the generator's own backing file and current value.
2. Route the physical signal and bind the lamp:

```text
electrical route boardwire dispatchhost@BoardingFlag east
east
electrical boardlamp bind BoardingLamp boardwire
electrical boardlamp threshold BoardingLamp 0.5
electrical boardlamp mode BoardingLamp above
west
```

3. From FileManager on the dispatch host, use `type use host` and `type write boarding-notice.txt 08:10 Market Local | Expected 08:25 | Platform 1 | Now boarding at the east gate.` Exit the app. Prepare the notice for the specific train before arming it. On the same host create `programming new program WatchBoarding`, set the return type to `boolean`, and enter this source:

```futureprog
if (fileexists("boarding-notice.txt") == false)
    return false
end if
waitsignal("BoardingFlag")
var notice = readfile("boarding-notice.txt")
if (@notice == "")
    return false
end if
if (writefile("running.txt", @notice))
    return writemediaframe("media-out", @notice)
end if
return false
```

4. With the control file at 0, run `programming compile WatchBoarding`, then `programming execute WatchBoarding`. The one-shot program waits for a non-zero signal. When boarding opens, the dispatcher uses `programming item dispatchhost file write 1`. The physical lamp lights and the program sends the boarding notice as the new running bulletin. On the platform, `look clockscreen` and `look gatescreen` now show “Now boarding at the east gate.”
5. At departure, write 0 to the control file to extinguish the lamp. Run `PostRunning` to issue the departed status or the next train. Prepare a fresh boarding notice and arm one watcher for the next service. If the train is cancelled before boarding, use `programming processes` and `programming kill <process-id>` to disarm the pending watcher.

The controller and the host are two file owners on the same physical item. Writing a host file also called `boarding.txt` creates a different file. To change the live control from a terminal, use FileManager's `type owners`, select the generator owner and `type write boarding.txt 1`. A signal wait resolves a source on the execution host item. A bare sensor across the map is outside that scope. The lamp follows the cable even when nobody has opened an app or started the handover program.

For a camera at the gate, fit a host with a `ComputerMediaInterface` and physically connect the camera output to a compatible input. In `programming app Media` use `type inputs` to find its name, then `type record <input> as eastgate`. Use `type jobs` and `type stop <job-id>` when the shift ends. Numeric boarding signals carry no pictures. The [automation guide](Automation_Systems_Builder_Guide.md) shows the camera, monitor, splitter, private feed and event-recording arrangements.

## File transfer, boards and mail for employees

### Share a working copy with another station

The platform screens use Media. FTP is useful for a different job: giving another station a text copy for its shift folder. After the first bulletin has created `running.txt`, an administrator connected to the dispatch host can run:

```text
programming terminal owner host
programming ftp service on
programming ftp file publish running.txt
programming ftp file list
```

From a connected staff terminal at another reachable station, open `programming app FileManager`, then `type show public <dispatch-address> running.txt` to read the current text, or `type copy public <dispatch-address> running.txt to host` for a local copy. Only publish files intended for any reachable reader. A local copy keeps its edition until someone fetches it again. For writable transfers an administrator can create a host-local account with `programming ftp account add <user> <password>`. In `programming app FTP`, use `type open <dispatch-address>`, `type login <user> <password>`, `type owners` and `type use <owner>`. The writer account has broad remote file access. A platform receiver needs no FTP account.

### Expose a board and mailboxes for staff

For this optional service, an administrator at the dispatch console uses an unused domain, your station's calendar ID, and individual in-game passwords in place of the brackets. A board can exist without a physical noticeboard item.

```text
board create "Station Notices" <calendar-id>
programming network domain add reedbank.net
programming network account add dispatcher@reedbank.net <dispatch-password>
programming network account add porter@reedbank.net <porter-password>
programming boards add <new-board-id>
programming boards service on
programming mail service on
programming network
programming boards
programming mail
```

Mail, Boards and gateway login share the network domain and identities. Create each once. The mail administration commands also manage those hosted domains and accounts. FTP writer accounts use their own host-local usernames. Turning on Boards advertises the service when it also has a hosted board. Check the advertisement from another staff desk using `type services <dispatch-address>` in Directory.

On a connected staff desk, publish the first notice:

```text
programming app Boards
type hosts
type open <dispatch-address>
type login dispatcher@reedbank.net <dispatch-password>
type boards
type use <new-board-id>
type post Market-day boarding
```

In the editor, write “Open the east gate for market passengers when the boarding lamp lights” and save. The porter signs in with their own account, selects the same board, and uses `type list` and `type read <post-id>`. Users can delete their own network posts. Reading also requires a login. If a board carries confidential traffic, control network reachability and who can use it. Exposing a board on a public route is different from granting a staff-only board role. Exit the app when finished.

For a message to one porter, open `programming app Mail`. Use `type login dispatcher@reedbank.net <dispatch-password>`, `type send porter@reedbank.net`, `type subject Late luggage van`, then `type body` to enter the message and `type post` to send it. The porter can sign in later and use `type inbox` and `type read <id>`. A recipient can be away, but the destination mail service must be reachable at send time. Disabling a departing employee's network account is a separate action from disabling their FTP writer account.

## When a desk or service goes quiet

| What the operator sees | Where to look |
| --- | --- |
| Cannot open a terminal session | Look at the terminal and host. Both must be switched on, powered and connected to one another. Check available watts and waiting loads with `grid status <electric-id>`. |
| The console works but Directory has no dispatch host | Inspect both powered hosts and adapters, the uplink plugs, the switches' exchange connections and the shared route. `programming app SysMon` reports the local equipment. |
| The host is visible but the receiver cannot subscribe | On dispatch check `programming media`, the `running` feed in Media, the input name and sibling reception. At the receiver check Directory's remote `services` and Media's `outputs`. |
| Both screens show an old bulletin | Check the update time. In dispatch inspect the host's `running.txt`, confirm the data route and reissue it. `PostRunning` can save a new file while the receiver is unreachable. |
| Only one screen updates | Both screens share the receiver and splitter. Inspect the affected monitor's power, binding and free splitter port. Reissue the bulletin after restoring the connection. |
| A clerk cannot find a program or the shift drive's files | Check `programming terminal status`, the mounted drive and the selected owner. Return to that owner before listing, editing or executing its programs. `programming apps` lists the built-ins. `programming list programs` lists authored programs. |
| Input goes to an open app, or a program appears stuck | Exit the foreground app before starting the next interactive program. Use `programming processes` on the correct owner to distinguish waiting for input, waiting for a signal, failure and completion. `programming kill <process-id>` ends an unwanted process. |
| The flag changes but the lamp stays dark | Inspect `programming item dispatchhost file`, `electrical dispatchhost`, the cable and `electrical boardlamp` in order. Check for a powered generator reading a numeric 1, the correct cable endpoint and an above-threshold lamp. |

For an offline shift, switch `dispatchnet` off. The boarding lamp still follows its local cable. The screens can retain their last received frame while dispatch continues editing. Restore the adapter, check the route from the staff service console if needed and run `ReissueRunning`. A visible old frame is not evidence that the feed is current.
