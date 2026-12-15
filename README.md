# Jackpot

A three-reel arcade game built with Unity 6000.7.0f1 using the supplied Slot Machine artwork. All credits are fictional.

![Jackpot game with center payline and payout table](gameplay.png)

## Play the WebGL build

Clone or download and extract the repository. With Python 3 installed, run this from the project root.

```sh
python -m http.server 8000 --bind 127.0.0.1 --directory Build/WebGL
```

Open [localhost on port 8000](http://127.0.0.1:8000/) in a WebGL 2 browser. The browser loads WebAssembly and game data over HTTP. Opening index.html directly can block those requests.

## Deploy to Vercel

Import the repository in Vercel, keep the root directory at `./`, select **Other** as the framework and leave build overrides off. Click **Deploy**. The root `vercel.json` publishes only the committed `Build/WebGL` folder. Unity is not required on Vercel.

For a CLI deployment, run `npx vercel` from the repository root to preview, then `npx vercel --prod` to publish. Check that the game loads and completes a spin in the preview.

After game changes, use **Slots → Build WebGL** and commit the updated `Build/WebGL` files before pushing to the connected branch.

## Controls and payouts

Start with **100 demo credits**. Only the three symbols between the gold lines count. All three must match. A single seven, a pair or a match outside the center line pays zero.

| Control | Action |
| --- | --- |
| **Number keys** | Type a whole number from 1 to one less than your balance. Enter confirms, Backspace edits, Esc cancels. Space or Spin confirms a valid entry and spins. |
| **−** and **+** or left and right arrow keys | Change the selected bet by one credit. |
| **Max Bet** | Select the balance minus one. Spin separately when ready. |
| **Spin**, the red lever or **Space** | Start one round. The wager and outcome are locked until the last reel stops. |
| **Sound** or **M** | Toggle the lever, reel stops and win jingles. |
| **Music** or **N** | Toggle the original 32-second Neon Swing loop independently of effects. Music starts off. |
| **Turbo** or **T** | Switch between 2.2 and 1.1 seconds per spin while idle. |
| **Replay** at one credit | Reset the balance to 100 and start a new session. |

The pay table shows **gross credits awarded** at the selected bet. Each bet is deducted once when the spin starts. For example, starting with 100 and betting 2 leaves 98 during the spin. A 7–7–7 result adds 60 for a final balance of **158**.

| Center line | Multiplier | Bet 1 | Bet 2 | Bet 5 | Bet 10 |
| --- | ---: | ---: | ---: | ---: | ---: |
| 7 · 7 · 7 | 30× | 30 | 60 | 150 | 300 |
| BAR · BAR · BAR | 14× | 14 | 28 | 70 | 140 |
| Bell · Bell · Bell | 10× | 10 | 20 | 50 | 100 |
| Cherries · Cherries · Cherries | 6× | 6 | 12 | 30 | 60 |

## Arcade features

The winning row lights up and the symbols pulse while coins arc past the reels. Three sevens trigger a longer fanfare and extra coins. These effects and Turbo leave every outcome and award unchanged. The demo balance panel tracks the most recent win, best win and completed spins for the current session.

[See a three-cherry win](Docs/win.png) · [View the portrait layout](Docs/portrait.png)

## Design and implementation

The supplied animation inspired the single center payline and staggered stops. Both landscape and portrait layouts keep all four winning triples visible while the player adjusts the bet.

- `Assets/Scripts/SlotRound.cs` owns the balance, three draws, payout and spin lock. The game supplies Unity's integer Random.Range with bounds 0 inclusive and 4 exclusive. Each draw has the same four choices, independent of the bet and previous wins. This is simulation-grade pseudorandomness.
- Four of the 64 equally likely triples pay, giving a 6.25% win probability. The theoretical gross return is (30 + 14 + 10 + 6) / 64 = 93.75% of wagers over many spins.
- `Assets/Animations/ReelMotion.cs` maps elapsed time to reel position. Each reel accelerates, cruises, slows and settles on its preselected symbol. Frame rate cannot change the result.
- `Assets/Scripts/Jackpot.cs` coordinates input, reel stops and sound cues. `SlotDisplay` handles layout and controls. `CabinetView` draws the cabinet and clipped symbols. The scene uses the prefab in `Assets/Prefabs`. The supplied artwork stays in `Assets/UI/Resources`.
- `Assets/Sounds` contains the original arcade effects. The optional `Tools/make_sounds.py` script regenerates them with Python's standard library.

## Open, verify and rebuild

1. Install Unity 6000.7.0f1 with Web Build Support. Add the repository root in Unity Hub.
2. Open `Assets/Scenes/Jackpot.unity` and press Play.
3. Run **Slots → Verify rounds**. The editor checks 64 triples at each of 99 starting bets, all 48 reel paths, invalid wagers, repeated spin attempts, double settlement, low balances and repeated max-bet wins.
4. Switch the active build profile to Web and select **Slots → Build WebGL**. This repeats verification and writes an uncompressed build to `Build/WebGL` for ordinary static HTTP hosting.
