namespace Cats_IA_WinForms
{
    partial class Form1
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
            chatTitle = new Label();
            messageTextBox = new TextBox();
            send = new Button();
            chat = new ListBox();
            SuspendLayout();
            // 
            // chatTitle
            // 
            chatTitle.AutoSize = true;
            chatTitle.BackColor = SystemColors.ActiveCaption;
            chatTitle.Font = new Font("Yu Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chatTitle.Location = new Point(12, 9);
            chatTitle.Name = "chatTitle";
            chatTitle.Size = new Size(389, 36);
            chatTitle.TabIndex = 0;
            chatTitle.Text = "AI Chat - Learn About Cats!";
            // 
            // messageTextBox
            // 
            messageTextBox.Location = new Point(12, 411);
            messageTextBox.Name = "messageTextBox";
            messageTextBox.Size = new Size(689, 27);
            messageTextBox.TabIndex = 1;
            // 
            // send
            // 
            send.BackColor = SystemColors.ActiveCaption;
            send.ForeColor = SystemColors.ActiveCaptionText;
            send.Location = new Point(707, 409);
            send.Name = "send";
            send.Size = new Size(81, 29);
            send.TabIndex = 2;
            send.Text = "Send";
            send.UseVisualStyleBackColor = false;
            send.Click += send_Click;
            // 
            // chat
            // 
            chat.FormattingEnabled = true;
            chat.Location = new Point(12, 61);
            chat.Name = "chat";
            chat.Size = new Size(776, 324);
            chat.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(chat);
            Controls.Add(send);
            Controls.Add(messageTextBox);
            Controls.Add(chatTitle);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label chatTitle;
        private TextBox messageTextBox;
        private Button send;
        private ListBox chat;
    }
}
