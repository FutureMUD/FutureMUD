# Embodied judges and counsel

A game can attach an AI Controlled definition to a judge who hears manual trials. The first courtroom needs one model-controlled judge, a defendant in custody, and two ordinary advocates. The advocates make the same argument checks they would make for a native judge. The model decides what to make of the evidence and advocacy separately on each charge.

## Three roles

| Participant | What reaches the role | Decisions and limits |
| --- | --- | --- |
| Presiding judge (implemented) | The local docket for defendants the judge can try, the current charge file, actual pleas, the performance of each side and perceived courtroom speech | Call a case, give the floor to the parties, decide each allegation and impose a sentence allowed by its law. The model may ask questions or wait. It cannot file new evidence or speak for the accused. |
| Prosecutor (designed) | Public charge file for the case assigned to this prosecutor, public testimony and its own case preparation | Identify what connects the accused to the offence, choose an open charge and make an argument using the native prosecution check. Concede a gap or ask a relevant witness a question through ordinary speech. |
| Defence advocate (designed) | The same public file and public testimony, statements actually communicated by the client, and this advocate's private preparation | Choose an open charge, test identification and alternative explanations, and argue using the native defence check. Advise a client privately when physically possible. The defendant owns the plea. |

For the two future model advocates, give the assigned party a typed case-read and argue tool, with an open charge scoped to the current hearing and side. Each charge permits one native argument roll per side. Choosing an argument should use the advocate's own skills, the law's difficulty and recorded evidence. A model should neither write its proficiency into the file nor read the other advocate's private plans. Wake on appointment and on receiving the floor. Replace the ordinary advocate's autonomous argument tick for that role when an embodied advocate is installed, so one side cannot argue twice. Treat spoken testimony as a statement attributed to its speaker. Authenticating exhibits and retaining testimony for later hearings would need separate tools. The first courtroom uses stock advocates.

### Prompts for the two advocate roles

For a later embodied prosecutor, Jonas Pike is a veteran who wants a charge list he could defend in public tomorrow. If a witness mentions an object, he might ask which object they saw. If another witness disputes the identification, he can ask what each could see before deciding how to present that charge. His native prosecution check still determines how effectively he puts his case.

For a later embodied defender, Mira Holt is a junior advocate who prepares carefully and dislikes bluffing. She wants her client to understand the proceedings. She can ask who recognised the property, separate what her client said from what she saw, and argue for a modest sentence on an admitted offence. A thoughtful choice of question and a poor native argument roll can coexist. In the first fixture their ordinary Lawyer AIs roll the arguments; these prompts describe the subsequent embodied roles.

## Building the first courtroom

Configure a legal authority's court, remand and release facilities, laws, punishments, legal classes and enforcement ranks first. Give the judge body a native rank with conviction power over the defendant's class. A builder grant alone cannot turn an ordinary bystander into a magistrate. Place ordinary counsel in the courtroom. Use a prosecutor patrol leader or a court-appointed Lawyer NPC with native accusation power over this defendant. Provide a separate retained or court-appointed defender.

On the judge's AI Controlled definition, set a role and voice suited to the jurisdiction. For example, a magistrate might want to hear everyone before the market opens, value precise identification, and ask a lawyer why a particular object connects a defendant to the charge. Give that character an agenda and these builder settings. Substitute the actual room identifiers and add each permitted remand room separately.

```text
ai set agenda Call eligible cases. Read each charge file. Hear both sides and weigh what they establish separately on each charge. Give brief public grounds for each finding. Wait while the parties have the floor and return to unfinished hearings.
ai set area add <courtroom>
ai set area add <remand room>
ai set tools add court_docket
ai set tools add court_summon
ai set tools add court_case
ai set tools add court_advance
ai set tools add court_rule
ai set tools add court_sentence
ai set tools add speak
ai set tools add wait
ai set capability speak on
ai set attention direct on
ai set wake interval 1 minute
ai set embodied on
ai set active on
```

Verify the loaded judge actually holds the rank after reloading the world. On the disposable fixture, an ordinary clan invitation, acceptance and promotion established durable membership. Use `trial docket` as a qualified observer to confirm the accused is awaiting trial in native remand custody. Attach the definition to the judge and enable the world's NPC agent service. Court actions are available in the single-level embodied decision or the reasoning layer. In a tiered definition, route periodic wakes to reasoning or allow escalation to it. Use a wake interval and hourly request allowance that can carry a hearing through multiple turns. The builder can omit sentencing and reserve it for a human judge. The judge cannot skip a missing grant by requesting a broader tool group.

## What happens during a hearing

1. From the bench, the judge sees a bounded docket of known pending cases for the jurisdiction and permitted legal classes. Summoning requires the accused to be eligible, in an allowed room and in reach of the court's custody rules. Bail or another current hearing prevents transfer. The native summons brings the defendant to the courtroom and binds the manual trial to this presiding body.
2. Opening seats separate counsel. Each stage is an explicit decision to advance. After the introduction and reading of charges, the judge invites a plea on one charge at a time. Both the observation and the invitation receipt identify the current charge by number and name. A player can use `plead guilty` or `plead innocent`. After thirty seconds the court can move on with no plea recorded.
3. Each side argues each charge under native legal checks. The case observation reports which arguments have been heard and their outcomes. Each charge file supplies the formal allegation, named reporting party if recorded, identification status and available public automatic-evidence text. Hidden witness identities and staff-only forensic details stay out of the file. The judge can hear ordinary speech, ask a question, and give counsel time for closing remarks.
4. At verdict, the judge selects one open charge, a finding and a short public explanation. Acquittal finalises that charge. A guilty finding persists until sentencing. The judge can read the law's penalty range before choosing lenient, standard or severe for each guilty charge, and receives the sentence actually recorded. The law's own punishment strategy translates that choice into a fine, custody, bond or other authorised outcome. Native justice handles finalisation and release or imprisonment.
5. `trial` shows the current hearing to participants. Each model call gets fresh handles. The engine checks the judge, jurisdiction, defendant, presider, hearing phase and charge again when the call returns. A second judge cannot take over through these tools. An authorised human judge can complete the hearing using the normal `convict` and `acquit` commands if the model or its budget is unavailable.

## Comparing evidence and advocacy

The hearing identifies how each seated advocate can contribute. An ordinary engaged Lawyer AI, or the prosecutor leading a prosecution patrol, presents a native argument for each charge. The judge hears how persuasive the submission was at that charge's difficulty. A weak submission has been heard. A pending one has yet to be presented. Once both are heard the judge also sees which advocate made the more persuasive case, including an even match. Reading the file again uses the recorded results.

For example, a strong defence on a theft charge can persuade the judge that the identification in the file is uncertain. It cannot supply an alibi that nobody gave. With an ordinary prosecutor and a player defending, the judge can take the prosecution submission as complete and still hear the player's explanation. The usual closing window gives participants time to speak. Silence from an automatic advocate carries no evidentiary weight.

Use `ai set prompt show stockcounsel` to read the judge's instructions for hearings with automatic advocates, `ai set prompt stockcounsel` to edit them, and `ai set prompt reset stockcounsel` to restore the default. Existing definitions inherit the default. The controller supplies this guidance when the judge can read their own hearing and at least one seated advocate presents automatically. The judge still decides each charge.

An authorised enforcer can use `accuse Dorian Theft`. This files a charge, records who made it and identifies Dorian. The command takes no victim, owner, object or location. Those details can be present on other filings. The judge sees the particulars actually recorded, both when opening the file and when returning to a verdict on a later wake. A missing optional detail has no independent weight against the charge. A report that identifies the defendant counts as identification. A convincing challenge to that identification can still matter.

Some details already affect the native prosecution check. For example, a recorded third party makes the check easier and an unrecorded location makes it harder. The resulting argument is what the judge hears. Adding another penalty for the same circumstance would count it twice.

Use `ai set prompt show courtrecord` to read this guidance or `ai set prompt courtrecord` to edit it for local procedure. It applies during the judge's own hearing with either player or automatic counsel. To compare strong and weak cases, vary the actual advocacy or introduce a specific conflicting account. Leave the filing and other case conditions fixed when testing how the judge responds to that change.

## Disposable courtroom playtest

The following runs predate the correction to how the judge reads optional filing details. They document the behaviour that prompted it.

Ada Mercer presided over Dorian Vale's hearing in the Ground Floor courtroom. Jonas Pike prosecuted and Mira Holt defended. Both used the ordinary Lawyer AI. Ada was the only participant calling OpenAI. In this fixture the native prosecution and defence trait expressions evaluated to 90 and 25 respectively. Those are inputs to the legal checks. They do not prescribe the outcome of either argument.

| Charge | What Ada read from the charge file | Native prosecution | Native defence |
| --- | --- | --- | --- |
| Theft | Japheth reported an identified defendant. The file named neither the property nor the victim. | Minor fail | Minor fail |
| Littering | Corin Marsh reported an identified defendant dropping a short stick of white chalk in the jail foyer. | Major pass | Minor fail |

Both files reported no additional automatic evidence. The chalk actually existed and the offence had witnesses. Ada received the named reporting party and the charge details a judge could see. She discovered the court tool group on a scheduled wake, called Dorian from remand and asked to read both files. A server restart during pleas restored Ada as presider, Dorian's pending plea and both ordinary counsel. On a later wake she gave the lawyers the floor and heard their native argument results. The trial progressed through closing arguments without staff advancing it.

Ada acquitted Dorian on both charges and he was released. On theft she cited the missing property and owner. On littering she accepted that the report identified Dorian, but wanted corroboration of the act. The observation contained the result of Jonas's argument, without his underlying testimony. This matters when comparing lawyers: changing a lawyer's skill changes the weight of the argument the judge hears, but cannot create a witness deposition.

The first run also exposed two presentation problems. After restart Ada repeated the theft question while the next plea was due. Her public grounds quoted internal roll labels and ended mid-word. The controller now identifies the specific plea before the court, describes arguments in the same language as the ordinary courtroom emote and delivers the full validated public explanation.

In a separate copy restored at the plea stage, Ada correctly asked for a plea on charge 2, littering. The tester entered an ordinary guilty plea as Dorian and restarted the server. The original acquittals stayed in the first copy. The replay's littering law allowed a fine between 1m and 2m in the local currency. Ada again acquitted on theft, found Dorian guilty of littering and selected the lenient sentence. The engine recorded a 1m fine (60 base currency units) on the charge, put 60 on the payable balance and released him. After a cold restart, Dorian’s score showed 1m owed and the ordinary fine-payment command listed charge 41 as unpaid. The hearing and both lawyer engagements had ended. The guilty plea and fine range were fixture inputs. Ada selected both findings and the sentence through her court tools.

In the original replay Ada sometimes invited additional remarks from stock counsel over an extra wake. This prompted the per-side delivery information and the `stockcounsel` instruction section described above.

### Replaying with automatic advocacy

In a fresh copy restored to the Case stage, Jonas and Mira made their own checks on both charges. Ada read both files and advanced to closing without asking either lawyer to testify or give another speech. She eventually acquitted on theft, citing the missing item and owner despite persuasive advocacy. She convicted on littering, citing the identified chalk, the location and the stronger prosecution submission. During the closing window she had prematurely spoken as if she would acquit on both charges. The default judge prompt now directs her to reserve public grounds for the verdict action that records and announces each finding.

With that instruction, a second fresh hearing saw Ada inspect both charges, give the parties 30 seconds of quiet closing time, then open Verdict and announce each finding through `court_rule`. Neither lawyer was asked for further testimony. On theft she acknowledged the prosecution's clear advantage but found the property and victim unspecified and the defence plausible. On littering the defence put forward a solid argument nearly as persuasive as the prosecution's. Ada found the identification insufficient. She acquitted on both charges and the game released Dorian. The hearings used fresh rolls and model decisions; they demonstrate how the results enter the judge's reasoning, without establishing that a particular skill margin determines the verdict.

### Replaying the same filing

The original theft charge came from Japheth entering `accuse Dorian Theft`. The old trial description inserted “an unidentified thing” and “an unnamed victim”. Ada’s original agenda also asked her to distinguish an observed act from an unsupported allegation. That made the source of the filing a confounding factor in the earlier comparison.

In the corrected replay the theft file read “Filed charge: Theft. The record identifies the defendant. Reporting party: Japheth.” Ada began with a neutral agenda and heard fresh native arguments. With a minor advocacy advantage for prosecution on theft, she convicted, citing the identification and the strength of the prosecution despite a convincing defence. On littering, she cited the recorded chalk and place and a larger prosecution advantage. The theft charge acquired no additional evidence between these hearings.

In the paired replay, the lawyers exchanged their native skill advantages. The defence made a much stronger argument on theft and Ada acquitted on that ground while acknowledging the identification. She convicted on littering, where the prosecution still had a narrow advantage. Her first public theft ruling made it sound as if the prosecutor had called his own case weak. The case file and the judge's instructions now identify advocacy ratings as the judge's assessment of what she heard. An actual admission requires someone to make it in play.

With those exact argument results restored at Verdict, Ada again acquitted on theft. She acknowledged Japheth's report and the identification, then gave her own assessment that the prosecution's case was weak and the defence submission exceptionally strong. She again convicted on littering, citing Corin's chalk report and the arguments she heard.
