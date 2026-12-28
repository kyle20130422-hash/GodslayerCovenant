# Code Review Checklist

Before accepting any change:

## Project integrity
- [ ] Targets Unreal Engine 5.7.4.
- [ ] No accidental engine-version change.
- [ ] No generated Binaries / Intermediate / Saved / DerivedDataCache.
- [ ] No credentials or machine-specific local paths.
- [ ] Binary source assets are tracked with Git LFS where configured.

## Code quality
- [ ] Headers include only required dependencies.
- [ ] UPROPERTY/UFUNCTION exposure is intentional.
- [ ] Runtime logic is modular and not placed in one giant character class.
- [ ] Null references, object lifetime, and delegate cleanup are handled.
- [ ] Tick is not used where events/timers are more appropriate.
- [ ] Network/multiplayer assumptions are not added unless required.
- [ ] Data tuning is exposed through data assets/config where appropriate.

## Design integrity
- [ ] Confirmed lore and weapon rules remain unchanged.
- [ ] Legacy story material is not treated as canon.
- [ ] Dragon Clan is not merged with Dragonkin without approval.
- [ ] New story or mechanics are labeled PROPOSAL until approved.

## Evidence
- [ ] Exact build/test command is reported.
- [ ] Actual output is included.
- [ ] In-editor behavior is marked verified only if tested.
- [ ] Remaining limitations are documented.
