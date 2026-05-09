using System;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace SpeechtoText
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine speechRecognitionEngine;
        private bool isListening = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            speechRecognitionEngine = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("en-US"));

            
            speechRecognitionEngine.SetInputToDefaultAudioDevice();

            
            Grammar grammar = new DictationGrammar();
            speechRecognitionEngine.LoadGrammar(grammar);

            
            speechRecognitionEngine.SpeechRecognized += recognizer_SpeechRecognized;

           
            this.FormClosing += Form1_FormClosing;
        }

        private void recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
        
            if (txtText.InvokeRequired)
            {
                txtText.Invoke(new Action(() =>
                {
                    txtText.Text += e.Result.Text + Environment.NewLine;
                }));
            }
            else
            {
                txtText.Text += e.Result.Text + Environment.NewLine;
            }
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            
            if (!isListening)
            {
                try
                {
                    
                    speechRecognitionEngine.RecognizeAsync(RecognizeMode.Multiple);
                    isListening = true;
                    button1.Text = "Listening...";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ses motoru başlatılamadı: " + ex.Message);
                }
            }
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            
            if (isListening)
            {
                speechRecognitionEngine.RecognizeAsyncStop();
                isListening = false;
                button1.Text = "Press to speak";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (speechRecognitionEngine != null)
            {
                speechRecognitionEngine.Dispose();
            }
        }
    }
}