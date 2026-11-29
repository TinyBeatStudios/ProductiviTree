<%@ Page Title="Study Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Pomodoro.aspx.cs" Inherits="UI_Layer.Pomodoro" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>

        /* Full-page botanical background */

        html,
        body {
            min-height: 100%;
            background: linear-gradient(
                145deg,
                var(--page-background),
                var(--page-background-end)
            ) !important;
            background-attachment: fixed !important;
        }

        /* Dashboard color palette */

        .pomodoro-dashboard {
            --forest: var(--text-primary);
            --cream: var(--surface);
            --leaf: var(--accent);
            --muted: var(--text-muted);

            max-width: 1100px;
            margin: 30px auto;
            padding: 35px;
            border-radius: 24px;
            background: transparent;
            color: var(--forest);
            font-family: 'Segoe UI', sans-serif;
        }

        .pomodoro-dashboard h1,
        .pomodoro-dashboard h3,
        .pomodoro-dashboard h5,
        .pomodoro-dashboard h6 {
            color: var(--forest);
        }

        .dashboard-heading {
            margin-bottom: 30px;
        }

        .dashboard-heading h1 {
            font-size: clamp(28px, 5vw, 42px);
            font-weight: 700;
            letter-spacing: -1px;
            margin-bottom: 10px;
        }

        .dashboard-heading p {
            color: var(--muted);
            font-size: 16px;
        }

        .pomodoro-panel {
            background-color: var(--cream);
            border: 1px solid var(--border);
            border-radius: 20px;
            padding: 25px;
            margin-bottom: 20px;
            box-shadow: 0 5px 15px var(--panel-shadow);
        }

        /* Collapsible timer settings */

        .settings-menu {
            padding: 20px 25px;
        }

        .settings-menu summary {
            cursor: pointer;
            font-size: 20px;
            font-weight: 600;
            list-style: none;
            display: flex;
            align-items: center;
            justify-content: space-between;
            color: var(--forest);
        }

        .settings-menu summary::-webkit-details-marker {
            display: none;
        }

        .settings-menu summary::after {
            content: "\25BC";
            font-size: 13px;
        }

        .settings-menu[open] summary::after {
            content: "\25B2";
        }

        .settings-menu summary:focus-visible {
            outline: 2px solid var(--forest);
            outline-offset: 5px;
        }

        .settings-content {
            margin-top: 20px;
        }

        /* Timer duration guidelines */

        .timer-guidelines {
            background-color: var(--surface-soft);
            border-left: 4px solid var(--leaf);
            border-radius: 10px;
            padding: 15px 18px;
            margin-bottom: 25px;
        }

        .timer-guidelines h6 {
            font-weight: 600;
            margin-bottom: 8px;
        }

        .timer-guidelines p {
            font-size: 14px;
            margin-bottom: 8px;
            color: var(--muted);
        }

        .duration-hint {
            display: block;
            font-size: 13px;
            color: var(--muted);
            margin-top: 5px;
        }

        .pomodoro-dashboard .form-control {
            background-color: var(--input-background);
            color: var(--forest);
            border: 1px solid var(--input-border);
            border-radius: 10px;
            margin-top: 6px;
            padding: 10px;
        }

        .pomodoro-dashboard .form-control:focus {
            border-color: var(--forest);
            box-shadow: 0 0 0 3px var(--focus-shadow);
        }

        /* Productivity tree */

        .tree-container {
            text-align: center;
            margin: 0 auto 25px;
        }

        .tree-image-container {
            width: 230px;
            height: 230px;
            max-width: 100%;
            margin: 0 auto;
            border-radius: 50%;
            background: radial-gradient(
                circle,
                var(--surface-highlight) 0%,
                var(--surface-base) 60%,
                transparent 75%
            );
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .productivity-tree {
            width: 210px;
            height: 210px;
            max-width: 100%;
            object-fit: contain;
        }

        .tree-title {
            font-size: 21px;
            font-weight: 600;
            margin-top: 10px;
            margin-bottom: 8px;
        }

        .tree-growth-message {
            display: block;
            font-size: 15px;
            color: var(--muted);
            margin-bottom: 12px;
        }

        .tree-growth-track {
            width: 65%;
            max-width: 320px;
            height: 8px;
            margin: 0 auto;
            background-color: var(--progress-track);
            border-radius: 20px;
            overflow: hidden;
        }

        .tree-growth-fill {
            height: 100%;
            background: linear-gradient(90deg, var(--accent), var(--accent-strong));
            border-radius: 20px;
            transition: width 0.4s ease;
        }

        .tree-growth-percentage {
            display: block;
            font-size: 13px;
            color: var(--muted);
            margin-top: 8px;
        }

        .garden-divider {
            border: 0;
            border-top: 1px solid var(--border-soft);
            margin: 25px auto;
            width: 85%;
        }

        /* Main timer */

        .timer-display {
            font-size: clamp(55px, 10vw, 100px);
            font-weight: 700;
            font-variant-numeric: tabular-nums;
            color: var(--forest);
            line-height: 1.3;
            margin: 10px 0;
        }

        .timer-mode {
            display: inline-block;
            font-size: 16px;
            font-weight: 600;
            background-color: var(--surface-muted);
            color: var(--forest);
            padding: 8px 20px;
            border-radius: 25px;
        }

        .timer-message {
            display: block;
            font-size: 15px;
            margin-bottom: 15px;
            min-height: 24px;
        }

        .timer-controls {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-top: 25px;
        }

        .pomodoro-dashboard .btn {
            border-radius: 12px;
            padding: 11px 22px;
            font-weight: 600;
            transition: background-color 0.2s ease;
        }

        .timer-controls .btn {
            min-width: 110px;
        }

        .pomodoro-dashboard .btn-primary,
        .pomodoro-dashboard .btn-success {
            background-color: var(--button-primary);
            border-color: var(--button-primary);
            color: var(--button-primary-text);
        }

        .pomodoro-dashboard .btn-primary:hover,
        .pomodoro-dashboard .btn-success:hover {
            background-color: var(--button-primary-hover);
            border-color: var(--button-primary-hover);
        }

        .pomodoro-dashboard .btn-warning {
            background-color: var(--button-warning);
            border-color: var(--button-warning-border);
            color: var(--button-warning-text);
        }

        .pomodoro-dashboard .btn-warning:hover {
            background-color: var(--button-warning-hover);
        }

        .pomodoro-dashboard .btn-danger {
            background-color: var(--button-danger);
            border-color: var(--button-danger-border);
            color: var(--button-danger-text);
        }

        .pomodoro-dashboard .btn-danger:hover {
            background-color: var(--button-danger-hover);
        }

        .pomodoro-dashboard .btn:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }

        .pomodoro-dashboard .progress {
            height: 10px;
            margin: 20px auto;
            width: 85%;
            background-color: var(--progress-track);
            border-radius: 20px;
            overflow: hidden;
        }

        .pomodoro-dashboard .progress-bar {
            background-color: var(--accent) !important;
            border-radius: 20px;
        }

        /* Study statistics */

        .stat-panel {
            padding: 22px 15px;
        }

        .stat-icon {
            display: block;
            font-size: 26px;
            margin-bottom: 10px;
        }

        .stat-value {
            display: block;
            font-size: 34px;
            font-weight: 700;
            color: var(--forest);
            margin-bottom: 5px;
        }

        .stat-panel h5 {
            font-size: 15px;
            font-weight: 500;
            color: var(--muted);
            margin-bottom: 0;
        }

        /* Focus Soundscape */

        .soundscape-panel {
            text-align: center;
            padding: 30px;
        }

        .soundscape-heading {
            font-size: 26px;
            font-weight: 700;
            margin-bottom: 10px;
            color: var(--forest);
        }

        .soundscape-description {
            color: var(--muted);
            font-size: 15px;
            margin-bottom: 25px;
        }

        .soundscape-options {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 15px;
        }

        .sound-option {
            background-color: var(--surface-muted);
            border: 2px solid var(--border);
            border-radius: 18px;
            padding: 25px 15px;
            color: var(--forest);
            cursor: pointer;
            transition: background-color 0.2s ease;
            width: 100%;
            font-family: inherit;
        }

        .sound-option:hover {
            background-color: var(--surface-highlight);
        }

        .sound-option.active {
            background-color: var(--surface-highlight);
            border-color: var(--accent-strong);
        }

        .sound-option:focus-visible {
            outline: 2px solid var(--text-primary);
            outline-offset: 4px;
        }

        .sound-icon {
            display: block;
            font-size: 38px;
            margin-bottom: 12px;
        }

        .sound-name {
            display: block;
            font-size: 17px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .sound-description {
            display: block;
            font-size: 13px;
            color: var(--muted);
        }

        .sound-player {
            margin-top: 25px;
            padding: 20px;
            background-color: var(--surface-soft);
            border-radius: 15px;
        }

        .sound-status {
            display: block;
            font-size: 15px;
            font-weight: 600;
            color: var(--forest);
            margin-bottom: 15px;
        }

        .sound-player audio {
            width: 100%;
            max-width: 450px;
        }

        .sound-loop-message {
            font-size: 13px;
            color: var(--muted);
            margin-top: 12px;
            margin-bottom: 0;
        }

        /* Dashboard footer */

        .garden-footer {
            text-align: center;
            font-size: 14px;
            color: var(--muted);
            margin-top: 10px;
        }

        /* Responsive layout */

        @media (max-width: 768px) {

            .pomodoro-dashboard {
                padding: 18px;
                margin: 15px auto;
                border-radius: 16px;
            }

            .pomodoro-panel {
                padding: 20px 15px;
            }

            .tree-image-container {
                width: 190px;
                height: 190px;
            }

            .productivity-tree {
                width: 175px;
                height: 175px;
            }

            .timer-controls .btn {
                min-width: 85px;
                padding: 10px 15px;
            }

            .tree-growth-track {
                width: 85%;
            }
        }

        @media (max-width: 600px) {

            .soundscape-options {
                grid-template-columns: 1fr;
            }

            .soundscape-panel {
                padding: 20px;
            }
        }

        @media (prefers-reduced-motion: reduce) {

            .pomodoro-dashboard .btn,
            .tree-growth-fill,
            .pomodoro-dashboard .progress-bar,
            .sound-option {
                transition: none;
            }
        }

    </style>

    <div class="pomodoro-dashboard">

        <!-- Dashboard heading -->

        <div class="dashboard-heading text-center">

            <h1>ProductiviTree</h1>

            <p>
                Grow your productivity, one session at a time.
            </p>

        </div>

        <asp:UpdatePanel ID="upPomodoro"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <asp:Timer ID="timerCountdown"
                    runat="server"
                    Interval="1000"
                    Enabled="false"
                    OnTick="timerCountdown_Tick" />

                <!-- Collapsible Timer Settings -->

                <details class="pomodoro-panel settings-menu">

                    <summary>Timer Settings</summary>

                    <div class="settings-content">

                        <div class="timer-guidelines">

                            <h6>Customize Your Study Experience</h6>

                            <p>
                                Choose study and break durations that
                                best fit your personal goals and study habits.
                            </p>

                            <p class="mb-0">
                                Please enter whole numbers within the
                                specified ranges. All durations must be
                                at least one minute.
                            </p>

                        </div>

                        <div class="row">

                            <div class="col-md-4 mb-3">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtFocus"
                                    Text="Focus Duration (minutes)" />

                                <asp:TextBox ID="txtFocus"
                                    runat="server"
                                    TextMode="Number"
                                    Text="25"
                                    min="1"
                                    max="180"
                                    step="1"
                                    aria-describedby="focusHint"
                                    CssClass="form-control" />

                                <small id="focusHint"
                                    class="duration-hint">

                                    Allowed: 1–180 minutes

                                </small>

                            </div>

                            <div class="col-md-4 mb-3">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtShortBreak"
                                    Text="Short Break (minutes)" />

                                <asp:TextBox ID="txtShortBreak"
                                    runat="server"
                                    TextMode="Number"
                                    Text="5"
                                    min="1"
                                    max="60"
                                    step="1"
                                    aria-describedby="shortBreakHint"
                                    CssClass="form-control" />

                                <small id="shortBreakHint"
                                    class="duration-hint">

                                    Allowed: 1–60 minutes

                                </small>

                            </div>

                            <div class="col-md-4 mb-3">

                                <asp:Label runat="server"
                                    AssociatedControlID="txtLongBreak"
                                    Text="Long Break (minutes)" />

                                <asp:TextBox ID="txtLongBreak"
                                    runat="server"
                                    TextMode="Number"
                                    Text="15"
                                    min="1"
                                    max="120"
                                    step="1"
                                    aria-describedby="longBreakHint"
                                    CssClass="form-control" />

                                <small id="longBreakHint"
                                    class="duration-hint">

                                    Allowed: 1–120 minutes

                                </small>

                            </div>

                        </div>

                        <asp:Button ID="btnSetTimer"
                            runat="server"
                            Text="Apply Settings"
                            CssClass="btn btn-primary"
                            OnClick="btnSetTimer_Click" />

                    </div>

                </details>

                <!-- Main Timer and Productivity Tree -->

                <div class="pomodoro-panel text-center">

                    <asp:Label ID="lblMessage"
                        runat="server"
                        CssClass="timer-message" />

                    <!-- Growing Tree -->

                    <div class="tree-container">

                        <div class="tree-image-container">

                            <asp:Image ID="imgTree"
                                runat="server"
                                ImageUrl="~/Images/Pomodoro/seed.png"
                                AlternateText="Productivity tree seed"
                                CssClass="productivity-tree" />

                        </div>

                        <h3 class="tree-title">
                            Your Productivity Tree
                        </h3>

                        <asp:Label ID="lblTreeMessage"
                            runat="server"
                            Text="Every great tree begins with a seed."
                            CssClass="tree-growth-message" />

                        <div class="tree-growth-track"
                            aria-hidden="true">

                            <div ID="treeGrowthBar"
                                runat="server"
                                class="tree-growth-fill"
                                style="width: 0%;">
                            </div>

                        </div>

                        <asp:Label ID="lblTreeGrowth"
                            runat="server"
                            Text="Tree Growth: 0%"
                            CssClass="tree-growth-percentage" />

                    </div>

                    <hr class="garden-divider" />

                    <!-- Countdown Timer -->

                    <asp:Label ID="lblMode"
                        runat="server"
                        Text="Focus Session"
                        CssClass="timer-mode" />

                    <div class="timer-display">

                        <asp:Label ID="lblTimer"
                            runat="server"
                            Text="25:00" />

                    </div>

                    <div class="progress">

                        <div id="progressBar"
                            runat="server"
                            class="progress-bar bg-success"
                            style="width: 0%;">
                        </div>

                    </div>

                    <div class="timer-controls">

                        <asp:Button ID="btnStart"
                            runat="server"
                            Text="Start"
                            CssClass="btn btn-success"
                            OnClick="btnStart_Click" />

                        <asp:Button ID="btnPause"
                            runat="server"
                            Text="Pause"
                            CssClass="btn btn-warning"
                            OnClick="btnPause_Click" />

                        <asp:Button ID="btnReset"
                            runat="server"
                            Text="Reset"
                            CssClass="btn btn-danger"
                            OnClick="btnReset_Click" />

                    </div>

                </div>

                <!-- Study Statistics -->

                <div class="row text-center">

                    <div class="col-md-4">

                        <div class="pomodoro-panel stat-panel">

                            <span class="stat-icon"
                                aria-hidden="true">
                                &#127793;
                            </span>

                            <asp:Label ID="lblSessions"
                                runat="server"
                                Text="0"
                                CssClass="stat-value" />

                            <h5>Completed Sessions</h5>

                        </div>

                    </div>

                    <div class="col-md-4">

                        <div class="pomodoro-panel stat-panel">

                            <span class="stat-icon"
                                aria-hidden="true">
                                &#9201;
                            </span>

                            <asp:Label ID="lblStudyTime"
                                runat="server"
                                Text="0"
                                CssClass="stat-value" />

                            <h5>Study Minutes</h5>

                        </div>

                    </div>

                    <div class="col-md-4">

                        <div class="pomodoro-panel stat-panel">

                            <span class="stat-icon"
                                aria-hidden="true">
                                &#127795;
                            </span>

                            <asp:Label ID="lblCycle"
                                runat="server"
                                Text="1 / 4"
                                CssClass="stat-value" />

                            <h5>Current Cycle</h5>

                        </div>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

        <!-- Focus Soundscape -->
        <!-- Outside UpdatePanel to prevent audio interruptions -->

        <section class="pomodoro-panel soundscape-panel">

            <h3 class="soundscape-heading">
                Focus Soundscape
            </h3>

            <p class="soundscape-description">
                Create a peaceful environment and find your focus.
                Choose a relaxing background sound to accompany
                your study session.
            </p>

            <div class="soundscape-options">

                <!-- White Noise -->

                <button type="button"
                    class="sound-option"
                    aria-pressed="false"
                    data-name="White Noise"
                    data-sound="<%= ResolveUrl("~/Sounds/Ambient/whitenoise1.mp3") %>"
                    onclick="selectFocusSound(this)">

                    <span class="sound-icon" aria-hidden="true">
                        &#127911;
                    </span>

                    <span class="sound-name">
                        White Noise
                    </span>

                    <span class="sound-description">
                        Minimize background distractions.
                    </span>

                </button>

                <!-- Gentle Rain -->

                <button type="button"
                    class="sound-option"
                    aria-pressed="false"
                    data-name="Gentle Rain"
                    data-sound="<%= ResolveUrl("~/Sounds/Ambient/rain.mp3") %>"
                    onclick="selectFocusSound(this)">

                    <span class="sound-icon" aria-hidden="true">
                        &#127783;
                    </span>

                    <span class="sound-name">
                        Gentle Rain
                    </span>

                    <span class="sound-description">
                        Relax with peaceful rainfall.
                    </span>

                </button>

                <!-- Flowing River -->

                <button type="button"
                    class="sound-option"
                    aria-pressed="false"
                    data-name="Flowing River"
                    data-sound="<%= ResolveUrl("~/Sounds/Ambient/river.mp3") %>"
                    onclick="selectFocusSound(this)">

                    <span class="sound-icon" aria-hidden="true">
                        &#127754;
                    </span>

                    <span class="sound-name">
                        Flowing River
                    </span>

                    <span class="sound-description">
                        Enjoy the calming sounds of nature.
                    </span>

                </button>

            </div>

            <!-- Audio Player -->

            <div class="sound-player">

                <span id="soundStatus"
                    class="sound-status"
                    aria-live="polite">

                    Select a sound to begin listening.

                </span>

                <audio id="focusAudio"
                    aria-label="Focus soundscape audio player"
                    controls="controls"
                    loop="loop"
                    preload="none">
                </audio>

                <p class="sound-loop-message">
                    Sounds automatically repeat until paused.
                    Adjust the volume using the audio controls.
                </p>

            </div>

        </section>

        <!-- Dashboard Footer -->

        <div class="garden-footer">

            Small steps today. Stronger habits tomorrow.

        </div>

    </div>

    <!-- Focus Soundscape Audio Functionality -->

    <script type="text/javascript">

        var focusAudio = document.getElementById("focusAudio");
        var soundStatus = document.getElementById("soundStatus");
        var selectedSoundName = "";

        // Set the initial volume to 40 percent.

        focusAudio.volume = 0.4;
        focusAudio.loop = true;

        // Select and play an ambient sound.

        function selectFocusSound(button) {

            var soundName = button.getAttribute("data-name");
            var soundPath = button.getAttribute("data-sound");

            var buttons = document.querySelectorAll(
                ".sound-option"
            );

            // Pause or resume the currently selected sound.

            if (button.classList.contains("active")) {

                if (focusAudio.paused) {
                    playFocusSound();
                } else {
                    focusAudio.pause();
                }

                return;
            }

            // Stop the previous sound before switching.

            focusAudio.pause();

            selectedSoundName = soundName;
            focusAudio.src = soundPath;
            focusAudio.loop = true;

            // Remove the previous selection.

            buttons.forEach(function (item) {

                item.classList.remove("active");
                item.setAttribute("aria-pressed", "false");

            });

            // Highlight the selected sound.

            button.classList.add("active");
            button.setAttribute("aria-pressed", "true");

            soundStatus.textContent =
                "Selected: " + selectedSoundName;

            playFocusSound();
        }

        // Begin audio playback.

        function playFocusSound() {

            var playback = focusAudio.play();

            if (playback !== undefined) {

                playback.catch(function (error) {

                    if (error.name !== "AbortError") {

                        soundStatus.textContent =
                            "Unable to play " +
                            selectedSoundName +
                            ". Please check the audio file.";

                    }

                });

            }

        }

        // Update the status when audio begins playing.

        focusAudio.addEventListener("playing", function () {

            soundStatus.textContent =
                "Now Playing: " + selectedSoundName;

        });

        // Update the status when audio is paused.

        focusAudio.addEventListener("pause", function () {

            if (selectedSoundName !== "") {

                soundStatus.textContent =
                    "Paused: " + selectedSoundName;

            }

        });

        // Display an error if the audio cannot be loaded.

        focusAudio.addEventListener("error", function () {

            soundStatus.textContent =
                "Unable to load " +
                selectedSoundName +
                ". Please check the audio file.";

        });

    </script>

</asp:Content>