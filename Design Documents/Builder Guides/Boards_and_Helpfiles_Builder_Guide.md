---
slug: boards-and-helpfiles
category: Communication and roleplay
summary: Build physical notice boards, control reading and posting, and author discoverable help for different audiences.
---

# Boards and helpfiles

A **board** stores dated posts that players can add and revisit. A **helpfile** explains a rule or workflow when someone asks. The board record holds the posts, and the physical item gives players an in-world way to reach them. Help topics have their own visibility rules.

Use a physical board when a place should present local notices and let characters contribute. The item controls who can see posts and who can add them; the board record stores the posts and the calendar used for their in-game dates. Use a helpfile for stable instructions. Give it a useful topic name, short summary, and keywords so players can find it through `help`.

The **remote Boards application** exposes board services through a network host. Follow the [computer, terminal and network services guide](Computers_Terminals_and_Network_Services_Builder_Guide.md) to configure a hosted service.

## Concepts and design choices

### Board record, board item and posts

Create a board record once, then connect one or more physical items to it. Every connected item shares that board's posts. This can be useful when two entrances should reach the same notice list, but ordinary `board read`, `board write` and `board delete` select the first nearby board item. Keep only one board item within reach when players use those commands. Use `board look <item>` to list posts for a specific item.

Each character post stores its title, body, posting time, in-game date, author name and a snapshot of the author's short and full descriptions. The item decides which author details ordinary readers see. Staff can see author name and timing information when they read posts. Account/system posts and other admin-only board tools are separate from a player's nearby-item workflow.

Posts stay on the record when the fixture moves or is removed. Staff can inspect a board record before placing a fixture. Players reach the record through a nearby board item.

### Access and presentation options

| Builder choice | Board component setting | Effect |
| --- | --- | --- |
| Who can read and list posts | `view <Boolean(Character) prog>` | Controls display and reading. The initial prototype uses the always-true prog. |
| What a denied reader sees | `cantview <message>` | Replaces the default refusal with a setting-appropriate explanation. |
| Who can post | `post <Boolean(Character) prog>` | Controls new posts. The initial prototype uses the always-true prog. |
| What a denied writer sees | `cantpost <message>` | Replaces the default refusal message. |
| Show the author’s name | `showname` | Toggles character name presentation for ordinary readers. |
| Show the author’s short description | `showsdesc` | Toggles the stored short-description snapshot. |
| Show the author’s full description | `showdesc` | Toggles the stored full-description snapshot. |

Read and post permissions are independent. A public market board might allow everyone to read but only market staff to post. A private staff board can use the same Boolean(Character) access prog for both settings. For an exclusive notice, leave posting open and restrict viewing; for a staff announcement channel, restrict posting while leaving reading public.

Use a clear denial message that tells the player what they can do next. Access progs should accept one Character and return Boolean. Test both an allowed and denied character after changing a prog. Fresh components allow reading and posting, so configure explicit access rules for private boards.

Turning off the three author toggles hides those fields from ordinary readers. Staff can still inspect author information, and deletion still checks who wrote the post. The stored fields reflect the character at the time of posting. Network-hosted Boards identify authors by their network account. See the remote Boards walkthrough in the [computer guide](Computers_Terminals_and_Network_Services_Builder_Guide.md#file-transfer-boards-and-mail-for-employees).

### Posting and ownership

Players use `board write <title>` at a nearby board and enter the post body in the editor. The game checks post access when the editor opens. At submission it checks both access and reach again, so the current rule still applies after a role change or a move. Titles are limited to fewer than 200 characters and post text to fewer than 5,000 characters. A player with read access can delete their own post by its current list number. Staff with read access can delete any post on the item. List the board again before deleting if posts have changed.

Boards are persistent records and posts are saved independently of the physical item. `board` commands let players list, read, write and delete posts on a nearby item. Admins also have `boards` to list configured boards, `board posts <board>` for an administrative listing, and `board view <post-id>` for a post from a virtual or physical board. Boards created with `board create` contribute new-post counts to the staff login summary. For item-specific design and review, use the normal editable component and item workflows.

### Scripted notices

A builder-authored FutureProg can publish posts as System or as a character, and revise or remove them later. The item still controls who can read and post in person. That lets a fixture serve as a read-only announcement board while a quest or event prog keeps it current. Board progs act on the shared board record, so their changes appear at every fixture linked to that record. Run them from trusted event handlers and keep fixture access progs free of posting side effects.

| FutureProg | Result |
| --- | --- |
| `board(id)` / `board(name)` | Finds an existing board by ID or exact, unique name. Returns null if the lookup fails. |
| `@board.posts` / `@board.postcount` | Gives the posts newest first, or the current count. |
| `boardpost(board, id)` | Finds a post on that board by its database ID, or returns null. |
| `addboardpost(board, title, text)` | Adds a post attributed to System and returns the new post, or null if the board or content is invalid. |
| `addboardpost(board, author, title, text)` | Adds a post owned by the supplied Character and saves their name and descriptions at the time of posting. Returns the new post or null if the author, board, or content is missing or invalid. |
| `editboardpost(board, id, title, text)` | Replaces the title and body while keeping the original author and date. Returns true on success. |
| `deleteboardpost(board, id)` | Removes the post from that board. Returns true on success. |

A `BoardPost` exposes `id`, `board`, `title`, `text`, `authorname`, `posttime` and `ingamedatetime`. Keep the post's database ID for later updates. The number shown by `board look` is its current position in the list. Titles and bodies require text and are limited to 200 and 5,000 characters respectively.

### Help topics and audience-specific text

A helpfile has a topic name, category, subcategory, tagline, keywords and main text. Keep names short enough to type, taglines useful as one-line summaries, and keywords aligned with the words a player is likely to try. Players can use `help` or `help on` to see visible categories and their subcategories, `help on <category> [<subcategory>]` to browse summaries, and `help search <words>` to search topic names, command aliases and keywords, category/subcategory and taglines. Search requires each word somewhere among those details. `help <topic>` opens an exact topic or command help; `help <category> <topic>` narrows a lookup to a category. Exact authored topic names take precedence. Quote a multi-word category when specifying a subcategory.

The whole help topic can have an availability prog. It accepts one Character and returns Boolean. A topic without a prog is public. Each **extra paragraph** is a separate text block paired with its own Boolean(Character) prog. Put shared instructions in the main text and add audience-specific details in the extra paragraphs. Extra paragraphs appear in their configured order, including after a restart. Character creation can show the main text of public topics and topics whose rule also accepts the applicant, such as a Boolean(Toon) prog.

Help access is evaluated for the reader. Categories, searches and topic results are drawn from topics visible to that reader. Builders can inspect and manage topics that are restricted to ordinary players; `hedit categories` is a staff overview of the full authored catalogue. When planning a prog, test the intended character cases and make sure the player-facing help index does not expose a restricted topic or its summary to the wrong audience.

## Worked example: the market crier

This example creates a public notice board in the market square. Any character can read and post. The room description of the loaded item is: “A market crier repeats important local news here.” To turn it into a restricted channel later, change the component's view or post prog and its matching denial echo; the post record itself does not need to change.

### Create and connect a board

Choose the calendar that the market uses for in-game post dates. Use a unique board name and quote it if it contains spaces. The command reports the new ID. Check it in the builder overview before connecting the component.

```text
board create MarketNotices <calendar-id>
boards
comp typehelp board
comp edit new board
comp set name MarketNoticesComponent
comp set desc A fixture for the market's public notices.
comp set board MarketNotices
```

For the public version, leave the default view and post progs in place. Use `comp set showname` if you want readers to see who posted each notice. Then submit and review the component before attaching it to an item.

```text
comp edit submit
comp review <component-id>
accept edit Reviewed market board access and presentation.
```

### Make the physical notice board

Use the component's approved Current revision. The item is a fixture with a short description players can target; give it the requested room line as its long description. Add other components, such as Holdable, only if the board should be portable.

```text
item edit new
item set unique market_crier_board
item set noun board
item set sdesc a market notice board
item set ldesc A market crier repeats important local news here.
item set desc
```

Enter the full description in the editor. For example, “The market crier calls out notices about new stalls, deliveries and upcoming market days.” Finish with `@` on its own line, then set the material and finish the item.

```text
item set material <solid-material>
item set add <current-board-component-id>
item validate
item edit submit
item review <item-prototype-id>
accept edit Reviewed market notice board fixture.
item load market_crier_board
```

Load the fixture while standing in the market square. Use `look` to check the room line and `look board` to inspect the fixture and its posts. `board write First market notice` opens the editor. Submit the text with `@` on its own line, then run `board look` and `board read 1`. The newest post appears first. The author can remove that post with `board delete 1`.

### Restrict a board or make an audience-specific help topic

For a market-clerks-only board, use a second board record and item in the clerks' room. Set both access progs on its Board component and give each refusal its own message. For announcements that everyone can read, leave the view prog open and restrict posting.

```text
comp set view <market-clerk-access-prog>
comp set post <market-clerk-access-prog>
comp set cantview Only market clerks may read this board.
comp set cantpost Only market clerks may post here.
```

Create a companion help topic called `Market Notices` to explain what belongs on the board and how to report outdated information. Give it category `Community`, subcategory `Market`, a tagline such as `Read and post notices at the market board`, and keywords including `market`, `notice`, `board`, and `post`. Keep the basic instructions in the public text. Add an extra paragraph restricted by a Boolean(Character) prog only if market clerks need further operational details.

## Mirror a public board to Discord

Choose a dedicated public board. Provide at least one current board component that uses the configured `AlwaysTrueProg` for viewing. Every current reading component for that board must use that unrestricted prog. A login count by itself gives no reading access. The engine excludes employment-host boards and the configured deaths, petitions and typo boards. Restrict writing separately if the channel should carry only official notices.

A HighAdmin can inspect the board, enable a new route or switch it off. Replace 17 and the channel ID with the actual numbers. Confirm that the bot has access to send messages in that guild channel.

```text
discordconfig mirror 17
discordconfig mirror 17 123456789012345678 public
discordconfig mirror 17 off
```

The final `public` is deliberate. Enabling the route publishes **new** titles and bodies outside the game. Use a board where writers know their words will be public. Posts by players, staff, the system and FutureProgs follow the same path. Author account IDs and stored character descriptions stay out of the copied message. Older posts stay in game. Replies in Discord cannot change the board.

An edit can affect a post that has not yet started sending. Changing or disabling the route cancels queued retries, and removing the post cancels an unsent delivery. A send already in progress may still arrive. Editing or deleting a delivered post does not change the external copy. If a correction matters, publish a follow-up. See [delivery and receipts](../Core/Discord_Bot_Protocol_and_Settings.md#story-delivery-and-receipts) for retry limits.

## Worked example: a read-only quest crier

Create a separate board record called `MarketQuestNotices` with `board create MarketQuestNotices <calendar-id>`. Make and approve a Board component and fixture as in the market example, using the settings below. Leave author names hidden if you want each notice to read as something the crier is saying.

```text
comp set board MarketQuestNotices
comp set view AlwaysTrue
comp set post AlwaysFalse
comp set cantpost The crier only repeats notices issued by the market clerk.
```

Create the publisher with the commands below. Leave static caching off. Keep the same title for each quest so a repeat announcement updates the existing post.

```text
prog edit new PublishMarketQuestNotice
prog set return boolean
prog set parameter add noticeboard board
prog set parameter add title text
prog set parameter add message text
prog set text
```

Paste this body into the editor and finish with `@` on its own line.

```futureprog
if (isnull(@noticeboard))
	return false
end if
foreach (post in @noticeboard.posts)
	if (@post.title == @title)
		return editboardpost(@noticeboard, @post.id, @title, @message)
	end if
end foreach
var added = addboardpost(@noticeboard, @title, @message)
return isnull(@added) == false
```

Try the following command as staff. As a player at the fixture, use `board look` and `board read 1`, then try `board write My notice` to check the refusal. Run the prog again with the same title and a different message to check that the original notice is updated.

```text
prog execute PublishMarketQuestNotice MarketQuestNotices "Find the missing courier" "Ask the market clerk which road the courier took."
```

Call the publisher from the quest's availability or stage-change prog. Pass `board("MarketQuestNotices")`, the quest's notice title, and the current instructions. For a notice that should disappear when the quest closes, have the closing prog find the corresponding post and call `deleteboardpost(@noticeboard, @post.id)`.

To credit the clerk as the author, add a Character parameter named `clerk` and use `addboardpost(@noticeboard, @clerk, @title, @message)` when creating the notice. Enable `comp set showname` if readers should see the name. Updates keep the original author.

## Author and discover help with `hedit`

`hedit` is a Junior Admin command. It edits a helpfile's text in the multiline editor. Changes appear immediately in game and existing topics persist on the regular world save. Deletion requires confirmation. Quote a multiword helpfile name when a command needs the topic argument.

```text
hedit new "Market Notices" Community Market Read and post notices at the market board
```

Enter the main help text in the editor. A short set of instructions is enough.

> Use `board look` by the market crier to see the latest notices. Use `board read <number>` to read one. Use `board write <title>` for market news such as a new stall or a change in opening hours.

Finish with `@` on its own line, then add search words and inspect the saved topic.

```text
hedit keywords "Market Notices" market notice board post crier
hedit show "Market Notices"
hedit list +market
```

Use `hedit name`, `tagline`, `category` and `subcategory` to maintain discovery metadata. `hedit text <topic>` replaces the main text. `hedit prog <topic> <prog>` restricts the whole topic; `hedit prog <topic> clear` makes it public again. For audience-specific additions, use `hedit extra add <topic> <prog>`, then inspect the numbered paragraphs with `hedit show`. `hedit extra text`, `hedit extra prog` and `hedit extra remove` revise, reassign or remove an extra paragraph. Confirm carefully before `hedit delete` because deletion cannot be undone.

Use `help`, `help on`, `help on Community`, `help search market notice`, and `help "Market Notices"` as a player to check that the public topic is easy to find and reads well. After changing a whole-topic rule or an extra paragraph rule, repeat the check with representative permitted and excluded characters. Staff can use `hedit categories` to find uneven category/subcategory organization and `hedit list +market` to inspect likely matches. For the complete current filters, see `hedit` and `help` command help in game.

## Further opportunities

A builder-side `hedit audit` could flag empty taglines, thin keyword coverage and references to renamed topics. A configurable archive policy could help busy notice boards keep current posts easy to find. Future player-facing discovery should continue to apply each topic's reader rule.

For a network-hosted Boards service, see the [computer guide](Computers_Terminals_and_Network_Services_Builder_Guide.md). For the native item lifecycle, see [item authoring](Item_Authoring_Guidelines.md) and [editable item review](Generic_Editable_Item_Builder_Workflows.md).
