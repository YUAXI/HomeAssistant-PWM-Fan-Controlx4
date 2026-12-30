# PWMx4 V2.0 enclosure and low-profile bracket

**English** · [简体中文](./README.zh.md)

Use the matching V2.0 base, cover and bracket. The bracket is optional for a freestanding unit. The enclosure measures 76.1 × 44.8 × 15.05 mm. The 3.5 mm bracket brings the total depth from the mounting panel to the cover to 18.55 mm. Allow extra space for tape, connectors and cables.

[Exploded view](../../../../docs/images/hardware/enclosure-v2.0-exploded.png) · [Assembly video](../assembly-guide/assembly-en.mp4) · [Mounting diagram](../assembly-guide/install.png)

## Print the fit tests first

Use the same material, orientation and slicer compensation for the tests and the final parts. Start with PETG, a 0.4 mm nozzle and 0.16 mm layers. Print at 100% scale. All dimensions below are in millimetres.

1. [pcb-test.stl](fit-tests/pcb-test.stl) is a shallow frame with all three locating keys and ten board stops. Disconnect power, align the board slots and lower the PCB gently. Check that it sits flat without lateral play. The open centre is for testing only.
2. [clip-test.stl](fit-tests/clip-test.stl) contains sections of the base, cover and bracket, from left to right in the slicer. Turn the cover right side up with the fan window facing the edge without removal notches. Test both cover clips, then the bracket claws. If the fit is too tight, clear debris from the slots and check first-layer expansion and dimensional compensation. Avoid forcing the clips or rescaling the parts.
3. These tests check local fit. Check the finished parts for warping, board thickness and clip engagement.

## Print the enclosure

| File | Orientation |
|---|---|
| [base.stl](base.stl) | Closed bottom down |
| [cover.stl](cover.stl) | Smooth outside face down, clips up |
| [mount.stl](mount.stl) | Back down, four claws up |

The files already use these orientations. In the slicer preview, check that the 0.90 mm ribs between vents and the approximately 1.51 mm bracket arms print continuously. Each long side has 8 vents measuring 2.15 × 5.20 mm. Leave room for airflow on both sides.

## Nominal fit dimensions

| Feature | Previous prototype | V2.0 |
|---|---:|---:|
| Width of the 3 PCB locating keys | 1.22 | 1.30 |
| Clearance per side at the 10 board stops | 0.12 | 0.08 |
| Gap from the 4 rigid hold-downs to the support ledge | 1.65 | 1.63 |
| Gap from the 4 foam pad seats to the support ledge | 1.95 | 1.92 |
| Clearance per side at the main cover guides | 0.12 | 0.08 |
| Cover hook engagement in the inner base groove | 0.60 | 0.64 |
| Cover slot width | 8.54 | 8.42 |
| Clearance per side between bracket arms and case | 0.13 | 0.09 |
| Bracket hook engagement in the outer case groove | 0.57 | 0.61 |
| Bracket slot width | 7.30 | 7.22 |

A short lead-in above the DC jack provides clearance.

## Fit the board and cover

- The model assumes a 1.586 mm PCB with about 0.044 mm clearance under the four hold-downs. Try assembling without foam first. For boards 1.63 mm or thicker, measure the available gap first. If the board bends, the seam is uneven or the cover will not seat, stop and locate the obstruction.
- If the board still moves vertically, try soft insulating foam about 0.4 mm thick at the [orange pad locations](../assembly-guide/pads.png). Stick the adhesive side to the plastic. Use two 2 × 2.5 mm pieces on the fan side and two 4 × 1.5 mm pieces opposite. The nominal gap is about 0.334 mm.
- Align the four fan windows and guide ribs. Press the clips alternately along the two long edges. To remove the cover, release the clips one at a time with a plastic pick in the two shallow rear notches.
- The 11.5 × 3.8 mm sensor opening cannot take four fully jacketed Ø3 mm cables at once. The four fan windows, three terminal screwdriver holes, USB-C and DC openings retain their original dimensions.

## Mounting options

**Screws.** Use two M4 flat-head screws with 90° countersinks. The 4.6 × 12 mm slots are 44 mm apart centre to centre, with about ±3.5 mm adjustment along each slot. The countersunk recesses measure 9.6 × 17.0 mm. Print the [A4 template](mounting-template.svg) at 100% and measure the 100 mm check line before marking holes. Choose screw length for the panel. Use a straightedge to check that both heads sit below the contact surface. Avoid washers under the heads and do not force raised heads into the recesses.

**Tape.** Apply two 60 × 8 mm strips of double-sided foam tape or suitable 3M tape, 31 mm apart centre to centre, at the [orange locations](../assembly-guide/tape.png). Follow the tape manufacturer's instructions for cleaning, pressure and bonding time. Secure cables separately. Long-term holding strength and heat tolerance on a cabinet surface remain unverified.

**Installation and removal.** Secure the bracket first. Align the case and press evenly until all four claws engage. To remove it, support the case, release both claws on one long edge and lift away from the opposite edge. If the clips resist, check for protruding screws, warping, support residue and stringing under the hooks.

## Models and checks

The [SolidWorks folder](../solidworks/) contains the base, cover and bracket. The [STEP folder](../step/) includes the individual parts and an [assembled model](../step/V2.0_Set.step) of the three plastic parts only. See the [assembly guide](../assembly-guide/) for orientation. The bodies and stops are imported solids. The side vents, cover windows and bracket holes use native cut features.

Each part rebuilt as one solid and all three production STLs were watertight. Static checks against the original PCB model found no interference. Both slots were checked at the centre and ±3.5 mm. The modelled 90° screw head was 8.4 mm in diameter and 2.4 mm high, leaving about 0.4 mm below the case. Clip force, service life, adhesive load capacity and temperature rise still need physical testing.
