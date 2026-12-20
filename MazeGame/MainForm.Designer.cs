namespace MazeGame
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            sizeInput = new NumericUpDown();
            createButton = new Button();
            resetButton = new Button();
            clearButton = new Button();
            gridPanel = new DoubleBufferedPanel();
            button1 = new Button();
            comboBox1 = new ComboBox();
            speedSlider = new TrackBar();
            resultsLabel = new Label();
            speedLabel = new Label();
            algorithmComboBox = new ComboBox();
            algorithmLabel = new Label();
            heuristicInfoLabel = new Label();
            resultsAlgoLabel = new Label();
            statusLabel = new Label();
            titleLabel = new Label();
            subtitleLabel = new Label();
            sizeLabel = new Label();
            paintLabel = new Label();
            tipTextLabel = new Label();
            resultsTitleLabel = new Label();
            logoPanel = new DoubleBufferedPanel();
            runHost = new DoubleBufferedPanel();
            statusDot = new Panel();
            leftPanel = new DoubleBufferedPanel();
            resultsPanel = new DoubleBufferedPanel();
            legendPanel = new DoubleBufferedPanel();
            headerLine = new Panel();
            divider1 = new Panel();
            divider2 = new Panel();
            divider3 = new Panel();
            divider4 = new Panel();
            resultsLine = new Panel();
            ((System.ComponentModel.ISupportInitialize)sizeInput).BeginInit();
            ((System.ComponentModel.ISupportInitialize)speedSlider).BeginInit();
            leftPanel.SuspendLayout();
            resultsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // logoPanel
            // 
            logoPanel.BackColor = Color.FromArgb(47, 98, 224);
            logoPanel.Location = new Point(24, 16);
            logoPanel.Name = "logoPanel";
            logoPanel.Size = new Size(30, 30);
            logoPanel.TabIndex = 30;
            logoPanel.Paint += logoPanel_Paint;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(233, 238, 251);
            titleLabel.Location = new Point(66, 14);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(214, 31);
            titleLabel.TabIndex = 31;
            titleLabel.Text = "Maze Search Game";
            // 
            // subtitleLabel
            // 
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new Font("Segoe UI", 9F);
            subtitleLabel.ForeColor = Color.FromArgb(124, 137, 168);
            subtitleLabel.Location = new Point(68, 46);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(258, 15);
            subtitleLabel.TabIndex = 32;
            subtitleLabel.Text = "BFS / DFS / UCS / Greedy / A* on one maze";
            // 
            // headerLine
            // 
            headerLine.BackColor = Color.FromArgb(35, 44, 68);
            headerLine.Location = new Point(16, 74);
            headerLine.Name = "headerLine";
            headerLine.Size = new Size(1108, 1);
            headerLine.TabIndex = 33;
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(22, 29, 46);
            leftPanel.Controls.Add(tipTextLabel);
            leftPanel.Controls.Add(divider4);
            leftPanel.Controls.Add(runHost);
            leftPanel.Controls.Add(divider3);
            leftPanel.Controls.Add(speedSlider);
            leftPanel.Controls.Add(speedLabel);
            leftPanel.Controls.Add(heuristicInfoLabel);
            leftPanel.Controls.Add(algorithmComboBox);
            leftPanel.Controls.Add(algorithmLabel);
            leftPanel.Controls.Add(divider2);
            leftPanel.Controls.Add(comboBox1);
            leftPanel.Controls.Add(paintLabel);
            leftPanel.Controls.Add(divider1);
            leftPanel.Controls.Add(clearButton);
            leftPanel.Controls.Add(resetButton);
            leftPanel.Controls.Add(createButton);
            leftPanel.Controls.Add(sizeInput);
            leftPanel.Controls.Add(sizeLabel);
            leftPanel.Location = new Point(16, 92);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(264, 576);
            leftPanel.TabIndex = 1;
            // 
            // sizeLabel
            // 
            sizeLabel.AutoSize = true;
            sizeLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            sizeLabel.ForeColor = Color.FromArgb(124, 137, 168);
            sizeLabel.Location = new Point(20, 18);
            sizeLabel.Name = "sizeLabel";
            sizeLabel.Size = new Size(37, 13);
            sizeLabel.TabIndex = 0;
            sizeLabel.Text = "GRID";
            // 
            // sizeInput
            // 
            sizeInput.BackColor = Color.FromArgb(15, 22, 38);
            sizeInput.BorderStyle = BorderStyle.FixedSingle;
            sizeInput.Font = new Font("Segoe UI", 10F);
            sizeInput.ForeColor = Color.FromArgb(233, 238, 251);
            sizeInput.Location = new Point(20, 36);
            sizeInput.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            sizeInput.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            sizeInput.Name = "sizeInput";
            sizeInput.Size = new Size(224, 27);
            sizeInput.TabIndex = 1;
            sizeInput.Value = new decimal(new int[] { 5, 0, 0, 0 });
            sizeInput.KeyDown += sizeInput_KeyDown;
            // 
            // createButton
            // 
            createButton.BackColor = Color.FromArgb(28, 37, 57);
            createButton.FlatAppearance.BorderColor = Color.FromArgb(35, 44, 68);
            createButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 46, 71);
            createButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 48, 74);
            createButton.FlatStyle = FlatStyle.Flat;
            createButton.Font = new Font("Segoe UI", 9.5F);
            createButton.ForeColor = Color.FromArgb(198, 210, 236);
            createButton.Location = new Point(20, 74);
            createButton.Name = "createButton";
            createButton.Size = new Size(224, 34);
            createButton.TabIndex = 2;
            createButton.Text = "Create Grid";
            createButton.UseVisualStyleBackColor = false;
            createButton.Click += createButton_Click;
            // 
            // resetButton
            // 
            resetButton.BackColor = Color.FromArgb(28, 37, 57);
            resetButton.FlatAppearance.BorderColor = Color.FromArgb(35, 44, 68);
            resetButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 46, 71);
            resetButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 48, 74);
            resetButton.FlatStyle = FlatStyle.Flat;
            resetButton.Font = new Font("Segoe UI", 9F);
            resetButton.ForeColor = Color.FromArgb(198, 210, 236);
            resetButton.Location = new Point(20, 116);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(108, 30);
            resetButton.TabIndex = 3;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = false;
            resetButton.Click += resetButton_Click;
            // 
            // clearButton
            // 
            clearButton.BackColor = Color.FromArgb(28, 37, 57);
            clearButton.FlatAppearance.BorderColor = Color.FromArgb(35, 44, 68);
            clearButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 46, 71);
            clearButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 48, 74);
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.Font = new Font("Segoe UI", 9F);
            clearButton.ForeColor = Color.FromArgb(198, 210, 236);
            clearButton.Location = new Point(136, 116);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(108, 30);
            clearButton.TabIndex = 4;
            clearButton.Text = "Clear Path";
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Click += clearButton_Click;
            // 
            // divider1
            // 
            divider1.BackColor = Color.FromArgb(35, 44, 68);
            divider1.Location = new Point(20, 160);
            divider1.Name = "divider1";
            divider1.Size = new Size(224, 1);
            divider1.TabIndex = 5;
            // 
            // paintLabel
            // 
            paintLabel.AutoSize = true;
            paintLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            paintLabel.ForeColor = Color.FromArgb(124, 137, 168);
            paintLabel.Location = new Point(20, 176);
            paintLabel.Name = "paintLabel";
            paintLabel.Size = new Size(42, 13);
            paintLabel.TabIndex = 6;
            paintLabel.Text = "PAINT";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(15, 22, 38);
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = new Font("Segoe UI", 10F);
            comboBox1.ForeColor = Color.FromArgb(233, 238, 251);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(20, 196);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(224, 26);
            comboBox1.TabIndex = 7;
            // 
            // divider2
            // 
            divider2.BackColor = Color.FromArgb(35, 44, 68);
            divider2.Location = new Point(20, 236);
            divider2.Name = "divider2";
            divider2.Size = new Size(224, 1);
            divider2.TabIndex = 8;
            // 
            // algorithmLabel
            // 
            algorithmLabel.AutoSize = true;
            algorithmLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            algorithmLabel.ForeColor = Color.FromArgb(124, 137, 168);
            algorithmLabel.Location = new Point(20, 252);
            algorithmLabel.Name = "algorithmLabel";
            algorithmLabel.Size = new Size(75, 13);
            algorithmLabel.TabIndex = 9;
            algorithmLabel.Text = "ALGORITHM";
            // 
            // algorithmComboBox
            // 
            algorithmComboBox.BackColor = Color.FromArgb(15, 22, 38);
            algorithmComboBox.FlatStyle = FlatStyle.Flat;
            algorithmComboBox.Font = new Font("Segoe UI", 10F);
            algorithmComboBox.ForeColor = Color.FromArgb(233, 238, 251);
            algorithmComboBox.FormattingEnabled = true;
            algorithmComboBox.Location = new Point(20, 272);
            algorithmComboBox.Name = "algorithmComboBox";
            algorithmComboBox.Size = new Size(224, 26);
            algorithmComboBox.TabIndex = 10;
            // 
            // heuristicInfoLabel
            // 
            heuristicInfoLabel.Font = new Font("Segoe UI", 8.25F);
            heuristicInfoLabel.ForeColor = Color.FromArgb(124, 137, 168);
            heuristicInfoLabel.Location = new Point(20, 304);
            heuristicInfoLabel.Name = "heuristicInfoLabel";
            heuristicInfoLabel.Size = new Size(224, 32);
            heuristicInfoLabel.TabIndex = 11;
            heuristicInfoLabel.Text = "Heuristic values: Manhattan distance to nearest goal.";
            heuristicInfoLabel.Visible = false;
            // 
            // speedLabel
            // 
            speedLabel.AutoSize = true;
            speedLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            speedLabel.ForeColor = Color.FromArgb(124, 137, 168);
            speedLabel.Location = new Point(20, 344);
            speedLabel.Name = "speedLabel";
            speedLabel.Size = new Size(94, 13);
            speedLabel.TabIndex = 12;
            speedLabel.Text = "SPEED   100 ms";
            // 
            // speedSlider
            // 
            speedSlider.BackColor = Color.FromArgb(22, 29, 46);
            speedSlider.Location = new Point(20, 364);
            speedSlider.Maximum = 500;
            speedSlider.Minimum = 10;
            speedSlider.Name = "speedSlider";
            speedSlider.Size = new Size(224, 45);
            speedSlider.TabIndex = 13;
            speedSlider.TickFrequency = 50;
            speedSlider.Value = 100;
            speedSlider.Scroll += speedSlider_Scroll;
            // 
            // divider3
            // 
            divider3.BackColor = Color.FromArgb(35, 44, 68);
            divider3.Location = new Point(20, 418);
            divider3.Name = "divider3";
            divider3.Size = new Size(224, 1);
            divider3.TabIndex = 14;
            // 
            // runHost
            // 
            runHost.BackColor = Color.FromArgb(22, 29, 46);
            runHost.Controls.Add(button1);
            runHost.Location = new Point(20, 436);
            runHost.Name = "runHost";
            runHost.Size = new Size(224, 52);
            runHost.TabIndex = 15;
            runHost.Paint += runHost_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(76, 141, 255);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(47, 98, 224);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(91, 151, 255);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(5, 5);
            button1.Name = "button1";
            button1.Size = new Size(214, 42);
            button1.TabIndex = 0;
            button1.Text = "RUN SEARCH";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // divider4
            // 
            divider4.BackColor = Color.FromArgb(35, 44, 68);
            divider4.Location = new Point(20, 500);
            divider4.Name = "divider4";
            divider4.Size = new Size(224, 1);
            divider4.TabIndex = 16;
            // 
            // tipTextLabel
            // 
            tipTextLabel.Font = new Font("Segoe UI", 8.25F);
            tipTextLabel.ForeColor = Color.FromArgb(124, 137, 168);
            tipTextLabel.Location = new Point(20, 514);
            tipTextLabel.Name = "tipTextLabel";
            tipTextLabel.Size = new Size(224, 48);
            tipTextLabel.TabIndex = 17;
            tipTextLabel.Text = "Click a cell to paint it. Set a start and a goal, then hit Run.";
            // 
            // gridPanel
            // 
            gridPanel.BackColor = Color.FromArgb(16, 23, 40);
            gridPanel.Location = new Point(296, 92);
            gridPanel.Name = "gridPanel";
            gridPanel.Size = new Size(512, 512);
            gridPanel.TabIndex = 2;
            gridPanel.Paint += gridPanel_Paint;
            gridPanel.MouseDown += gridPanel_MouseDown;
            gridPanel.MouseLeave += gridPanel_MouseLeave;
            gridPanel.MouseMove += gridPanel_MouseMove;
            gridPanel.MouseUp += gridPanel_MouseUp;
            gridPanel.MouseCaptureChanged += gridPanel_MouseCaptureChanged;
            gridPanel.Resize += gridPanel_Resize;
            // 
            // legendPanel
            // 
            legendPanel.BackColor = Color.FromArgb(22, 29, 46);
            legendPanel.Font = new Font("Segoe UI", 8.25F);
            legendPanel.Location = new Point(296, 616);
            legendPanel.Name = "legendPanel";
            legendPanel.Size = new Size(512, 52);
            legendPanel.TabIndex = 3;
            legendPanel.Paint += legendPanel_Paint;
            // 
            // resultsPanel
            // 
            resultsPanel.BackColor = Color.FromArgb(22, 29, 46);
            resultsPanel.Controls.Add(resultsLabel);
            resultsPanel.Controls.Add(resultsLine);
            resultsPanel.Controls.Add(statusLabel);
            resultsPanel.Controls.Add(statusDot);
            resultsPanel.Controls.Add(resultsAlgoLabel);
            resultsPanel.Controls.Add(resultsTitleLabel);
            resultsPanel.Location = new Point(824, 92);
            resultsPanel.Name = "resultsPanel";
            resultsPanel.Size = new Size(300, 576);
            resultsPanel.TabIndex = 4;
            // 
            // resultsTitleLabel
            // 
            resultsTitleLabel.AutoSize = true;
            resultsTitleLabel.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            resultsTitleLabel.ForeColor = Color.FromArgb(124, 137, 168);
            resultsTitleLabel.Location = new Point(20, 18);
            resultsTitleLabel.Name = "resultsTitleLabel";
            resultsTitleLabel.Size = new Size(57, 13);
            resultsTitleLabel.TabIndex = 0;
            resultsTitleLabel.Text = "RESULTS";
            // 
            // resultsAlgoLabel
            // 
            resultsAlgoLabel.AutoSize = false;
            resultsAlgoLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            resultsAlgoLabel.ForeColor = Color.FromArgb(76, 141, 255);
            resultsAlgoLabel.Location = new Point(20, 36);
            resultsAlgoLabel.Name = "resultsAlgoLabel";
            resultsAlgoLabel.Size = new Size(260, 34);
            resultsAlgoLabel.TabIndex = 1;
            resultsAlgoLabel.Text = "Ready";
            // 
            // statusDot
            // 
            statusDot.BackColor = Color.FromArgb(124, 137, 168);
            statusDot.Location = new Point(20, 80);
            statusDot.Name = "statusDot";
            statusDot.Size = new Size(8, 8);
            statusDot.TabIndex = 2;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = false;
            statusLabel.Font = new Font("Segoe UI", 9.5F);
            statusLabel.ForeColor = Color.FromArgb(201, 212, 238);
            statusLabel.Location = new Point(34, 72);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(246, 20);
            statusLabel.TabIndex = 3;
            statusLabel.Text = "Ready";
            // 
            // resultsLine
            // 
            resultsLine.BackColor = Color.FromArgb(35, 44, 68);
            resultsLine.Location = new Point(20, 102);
            resultsLine.Name = "resultsLine";
            resultsLine.Size = new Size(260, 1);
            resultsLine.TabIndex = 4;
            // 
            // resultsLabel
            // 
            resultsLabel.AutoSize = false;
            resultsLabel.Font = new Font("Consolas", 9.75F);
            resultsLabel.ForeColor = Color.FromArgb(201, 212, 238);
            resultsLabel.Location = new Point(20, 112);
            resultsLabel.Name = "resultsLabel";
            resultsLabel.Size = new Size(260, 448);
            resultsLabel.TabIndex = 5;
            resultsLabel.Click += resultsLabel_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 15, 26);
            ClientSize = new Size(1140, 684);
            Controls.Add(resultsPanel);
            Controls.Add(legendPanel);
            Controls.Add(gridPanel);
            Controls.Add(leftPanel);
            Controls.Add(headerLine);
            Controls.Add(subtitleLabel);
            Controls.Add(titleLabel);
            Controls.Add(logoPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Maze Search Game";
            ((System.ComponentModel.ISupportInitialize)sizeInput).EndInit();
            ((System.ComponentModel.ISupportInitialize)speedSlider).EndInit();
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            resultsPanel.ResumeLayout(false);
            resultsPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DoubleBufferedPanel gridPanel;
        private NumericUpDown sizeInput;
        private Button createButton;
        private Button resetButton;
        private Button clearButton;
        private ComboBox comboBox1;
        private Button button1;
        private TrackBar speedSlider;
        private Label resultsLabel;
        private Label speedLabel;
        private ComboBox algorithmComboBox;
        private Label algorithmLabel;
        private Label heuristicInfoLabel;
        private Label resultsAlgoLabel;
        private Label statusLabel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Label sizeLabel;
        private Label paintLabel;
        private Label tipTextLabel;
        private Label resultsTitleLabel;
        private DoubleBufferedPanel logoPanel;
        private DoubleBufferedPanel runHost;
        private Panel statusDot;
        private DoubleBufferedPanel leftPanel;
        private DoubleBufferedPanel resultsPanel;
        private DoubleBufferedPanel legendPanel;
        private Panel headerLine;
        private Panel divider1;
        private Panel divider2;
        private Panel divider3;
        private Panel divider4;
        private Panel resultsLine;
    }
}
