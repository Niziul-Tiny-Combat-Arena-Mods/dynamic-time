<p><strong>About the mod</strong></p>

<p>
    Dynamic Time Plugin is an BepInEx plugin for Arena.exe that dynamically adjusts and controls the in-game time of day.
</p>

<p><strong>Features include:</strong></p>

<ul>
    <li>
        <strong>Time Presets:</strong> Predefined time-of-day stages 
        (Dawn, Morning, Noon, Afternoon, Evening, Night) with associated in-game hours.
    </li>
    <li>
        <strong>Manual Time Control:</strong> Switch between time-of-day stages 
        using a single key press (default: <strong>0</strong>).
    </li>
    <li>
        <strong>Timescale Management:</strong> Toggle between paused and accelerated time modes 
        with another key press (default: <strong>9</strong>).
    </li>
    <li>
        <strong>Rebindable Keys:</strong> Both keys can be changed in
        <code>BepInEx\config\dynamic-time.cfg</code>.
    </li>
    <li>
        <strong>Dynamic Synchronization:</strong> Ensures the game environment adheres to the 
        current time preset when time is paused.
    </li>
</ul>

<p><strong>Mandatory Prerequisites</strong></p>

<ul>
    <li>
        <a href="https://store.steampowered.com/app/1347550/Tiny_Combat_Arena/" rel="nofollow">
            Tiny Combat Arena
        </a>
        &nbsp;(0.17.2.3) or high
    </li>
    <li>
        <a href="https://github.com/BepInEx/BepInEx/releases">
            BepInEx
        </a>
        &nbsp;(5.4.23.6)&nbsp;LTS (x64) version
    </li>
</ul>

<p><strong>Installation</strong></p>

<ol>
    <li>Extract the "dynamic-time.dll" file from the .zip archive;</li>
    <li>Place the extracted file in your "BepInEx\plugins" folder;</li>
    <li>
        On Linux/Proton, set the launch option
        <code>WINEDLLOVERRIDES="winhttp=n,b" %command%</code>.
    </li>
</ol>

<p><strong>Changelog</strong></p>

<ul>
    <li>[1.2.0.0]
        <ul>
            <li>Moved the preset-cycle and timescale-toggle keys into BepInEx config;</li>
        </ul>
    </li>
    <li>[1.1.0.0]
        <ul>
            <li>Rebuilt for Tiny Combat Arena 0.17.2.3 and BepInEx 5.4.23.6 x64;</li>
            <li>Fixed preset cycling and time comparison;</li>
            <li>Added null checks for the environment;</li>
        </ul>
    </li>
    <li>[0.1.0.0]
        <ul>
            <li>Initial release;</li>
        </ul>
    </li>
</ul>
