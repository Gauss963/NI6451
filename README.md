# USB-6451 Continuous Acquisition

A PySide6 desktop app for continuous, multi-channel analog data acquisition with an NI USB-6451 (or compatible NI-DAQmx device). It streams up to 16 analog input channels at a fixed high sample rate, shows a live decimated preview per channel, and writes full-rate data to disk in the background.

## Features

- Auto-detects NI-DAQmx devices, with manual entry as a fallback
- Per-channel enable/disable via checkboxes next to each live trace
- Live plot per channel with adjustable time window and Y-axis range
- Each trace prints its current voltage in its top-right corner (mean of the last 0.25 s, updated 4 times a second so it can be read)
- Continuous acquisition at a fixed rate (500,000 S/s/channel by default), streamed to temporary per-channel files every 10 seconds so full-rate data is never held entirely in RAM
- Background merge of temp files into a single `.npz` output file on stop, so the GUI never blocks on I/O
- Only selected channels are added to the DAQmx task, avoiding multiplexer ghosting from unused floating inputs

## Requirements

- Python 3
- [PySide6](https://pypi.org/project/PySide6/)
- [nidaqmx](https://pypi.org/project/nidaqmx/) (NI-DAQmx Python API)
- [NumPy](https://pypi.org/project/numpy/)
- NI-DAQmx driver installed, with a supported NI DAQ device connected

```bash
pip install PySide6 nidaqmx numpy
```

## Usage

```bash
python main.py
```

1. Select or refresh the NI-DAQmx device.
2. Choose an output folder for recordings.
3. Check the channels you want to acquire (`ai0`-`ai15`).
4. Click **Start** to begin acquisition; live traces update in the plot area.
5. Click **Stop** to end acquisition. Data is saved as `daq_YYYYMMDD_HHMMSS.npz` in the output folder, with one array per channel (e.g. `ai0`, `ai3`), plus `sample_rate` and `channels`.

## Configuration

All tunable parameters (sample rate, chunk size, flush interval, plot refresh rate, display decimation rate, live voltage refresh and averaging, time window and Y-range limits) live in [config.py](config.py).

## Project Structure

| File | Purpose |
| --- | --- |
| [main.py](main.py) | Application entry point |
| [main_window.py](main_window.py) | Main window UI and control wiring |
| [config.py](config.py) | Central location for all tunable parameters |
| [devices.py](devices.py) | NI-DAQmx device discovery |
| [daq_worker.py](daq_worker.py) | Creates/runs the DAQmx task and flushes acquired data to temp files |
| [finalize_worker.py](finalize_worker.py) | Background thread that merges temp files into the final `.npz` |
| [plot_widget.py](plot_widget.py) | Live multi-channel trace display (decimated rolling buffer) |
| [channel_plot.py](channel_plot.py) | Single-channel plot + enable checkbox |
| [channel_select.py](channel_select.py) | Standalone channel selector widget |
| [rolling_buffer.py](rolling_buffer.py) | Fixed-capacity circular buffer for live display data |

## Notes

- AI channels use RSE (single-ended) mode with a ±10 V range.
- Only the channels selected in the UI are added to the acquisition task; leaving unused channels unselected avoids exposing them to multiplexer ghosting from active neighboring channels.
- The live plot is decimated for display purposes only — the data written to disk is always full-rate.
- Stresses on the live plot come from [unit_conversion.py](unit_conversion.py). Both pressure lines (ai0 normal, ai1
  shear) use `P = 59.147 V + 1.254` bar, calibrated in place against the e-pump in T0238 and T0239: the e-pump reading
  with the pump stopped (no flow), six points from 346 to 1485 psi on the shear line, and 0 psi with the line unloaded
  (-16.5 mV). With the pump running at 8 mL/min the e-pump reads 24-29 psi more than the piston side, the pressure
  drop along the line, so readings taken with flow are not used for the calibration.

## C# / WinUI 3 port

A full rewrite of this application in C# and WinUI 3 lives under [`winui/`](winui/). It
targets the same hardware and writes the same `.npz` files, so recordings from either version
are interchangeable and `examples/read_example.py` reads both. Prebuilt Windows executables are
on the [Releases](https://github.com/Gauss963/NI6451/releases) page; see
[winui/README.md](winui/README.md) for how to build them.
