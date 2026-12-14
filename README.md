# Jackpot

A three-reel arcade game built with Unity 6000.7.0f1 using the supplied Slot Machine artwork. All credits are fictional.

![Jackpot game with center payline and payout table](gameplay.png)

## Play the WebGL build

Clone or download and extract the repository. With Python 3 installed, run this from the project root.

```sh
python -m http.server 8000 --bind 127.0.0.1 --directory Build/WebGL
```

Open [localhost on port 8000](http://127.0.0.1:8000/) in a WebGL 2 browser. The browser loads WebAssembly and game data over HTTP. Opening index.html directly can block those requests.

## Controls and payouts

Start with 100 credits. Use the arrows to adjust the bet one credit at a time from 1 to 10. Click **SPIN**, click the red lever or press **Space**. Only the symbols between the two gold lines count. A pair pays zero.

| Three matching symbols | Gross award at bet 1 | Bet 5 | Bet 10 |
| --- | ---: | ---: | ---: |
| Seven | 30 | 150 | 300 |
| BAR | 14 | 70 | 140 |
| Bell | 10 | 50 | 100 |
| Cherries | 6 | 30 | 60 |

The game deducts the wager once at spin start and adds the gross award after the last stop. The arrows stop at 1 and at the lower of 10 or your available balance. **Replay** restores 100 credits at zero.

## Design and implementation

The supplied animation inspired the single center payline and staggered stops. The extra touches are an animated lever, a small settling bounce and pulsing winning symbols. There are no wilds or substitute symbols.

- `Assets/Scripts/SlotRound.cs` owns the balance, three draws, payout and spin lock. The game supplies Unity's integer Random.Range with bounds 0 inclusive and 4 exclusive. Each draw has the same four choices, independent of the bet and previous wins. This is simulation-grade pseudorandomness.
- Four of the 64 equally likely triples pay, giving a 6.25% win probability. The theoretical gross return is (30 + 14 + 10 + 6) / 64 = 93.75% of wagers over many spins.
- `Assets/Animations/ReelMotion.cs` maps elapsed time to reel position. Each reel accelerates, cruises, slows and settles on its preselected symbol. Frame rate cannot change the result.
- `Assets/Scripts/Jackpot.cs` draws the supplied cabinet layers and clipped symbols at a shared scale. The scene uses the prefab in `Assets/Prefabs`. Artwork lives in `Assets/UI/Resources`.

## Open, verify and rebuild

1. Install Unity 6000.7.0f1 with Web Build Support. Add the repository root in Unity Hub.
2. Open `Assets/Scenes/Jackpot.unity` and press Play.
3. Run **Slots → Verify rounds**. The editor checks every triple, final reel positions, invalid wagers, repeated spin attempts and double settlement.
4. Switch the active build profile to Web and select **Slots → Build WebGL**. This repeats verification and writes an uncompressed build to `Build/WebGL` for ordinary static HTTP hosting.
