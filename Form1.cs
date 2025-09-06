using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using static marysTranslator.LanguagesList;


namespace marysTranslator
{
    public partial class Form1 : Form
    {
        private const string baseURL = "http://api.mymemory.translated.net";
        private HttpClient httpClient;
        public Form1()
        {
            InitializeComponent();
            httpClient = new HttpClient();

        }

        private async Task<string> TranslateAsync(string text, string sourceLang, string translatedLang)
        {
            string url = $"{baseURL}/get?q={Uri.EscapeDataString(text)}&langpair={sourceLang}|{translatedLang}";

            HttpResponseMessage response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string responseJson = await response.Content.ReadAsStringAsync();
            var translationResult = JsonConvert.DeserializeObject<TranslationResponse>(responseJson);

            if (translationResult.ResponseStatus == 200)
            {

                return translationResult.ResponseData.TranslatedText;
            }

            return string.Empty;
        }

        private void inputText_TextChanged(object sender, EventArgs e)
        {
            inputText.WordWrap = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AllowDrop = true;
            comboSourceLang.BorderRadius = 20;
            comboTranLang.BorderRadius = 20;

            try
            {
                var languages = LanguageList.Languages.Select(lang => lang.Long).ToArray();
                comboSourceLang.Items.AddRange(languages);
                comboTranLang.Items.AddRange(languages);

                comboSourceLang.SelectedIndex = 20;
                comboTranLang.SelectedIndex = 1;
            }
            catch (Exception ex){

                MessageBox.Show("Failed to fetch languages. Error \r\n" + ex);

            }
           
        }
       

        public class TranslationResponse
        {
            [JsonProperty("responseStatus")]
            public int ResponseStatus { get; set; }

            [JsonProperty("responseData")]
            public TranslationData ResponseData { get; set; }

            public string TranslatedText => ResponseData?.TranslatedText;

        }
        public class TranslationData
        {
            [JsonProperty("translatedText")]
            public string TranslatedText { get; set; }
        }

        public bool WordWrap { get; set; }

        private async void translatedText_TextChanged(object sender, EventArgs e)
        {

           string translated = translatedText.Text;

            translatedText.ScrollBars = ScrollBars.Vertical;
            translatedText.AcceptsReturn = true;
            translatedText.WordWrap = true;
        }

        private async void translateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string translatedTxt = await TranslateAsync(inputText.Text, comboSourceLang.SelectedItem.ToString(), comboTranLang.SelectedItem.ToString());
                translatedText.Text = translatedTxt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Translation failed. Please try again. Error \r\n" + ex);
                throw;
            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            inputText.Text = string.Empty;
            translatedText.Text = string.Empty;
            comboSourceLang.SelectedIndex = 20;
            comboTranLang.SelectedIndex = 1;
            
        }

        private void sourceEnter(object sender, EventArgs e)
        {
            //if(inputText.Text == "Type in here..")
            //{
            //    inputText.Text = "";
            //    inputText.ForeColor = Color.Black;
            //}
        }

        private void sourceLeave(object sender, EventArgs e)
        {
            //if (inputText.Text == "")
            //{
            //    inputText.Text = "";
            //    inputText.ForeColor = Color.Silver;
            //}
        }

        private void translatedEnter(object sender, EventArgs e)
        {
            if (translatedText.Text == "Translated text")
            {
                translatedText.Text = "";
                translatedText.ForeColor = Color.Black;
            }
        }

        private void translatedLeave(object sender, EventArgs e)
        {
            if (translatedText.Text == "")
            {
                translatedText.Text = "";
                translatedText.ForeColor = Color.Silver;
            }
        }

        private void sourceClick(object sender, MouseEventArgs e)
        {
            inputText.Text = "";
            if(inputText.Text == "Type in here..")
            {
                inputText.Text = "";
            }
            
        }

        private void translatedClick(object sender, MouseEventArgs e)
        {
            //translatedText.Text = "";
            //if(translatedText.Text == "Translated Text")
            //{
            //    translatedText.Text = "";
            //}
        }

        private void translatedText_MouseLeave(object sender, EventArgs e)
        {
            //translatedText.Text = "Translated Text";
        }

        private void inputText_MouseLeave(object sender, EventArgs e)
        {
            //inputText.Text = "Type in here..";
        }

        private void siticoneImageButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private Point _mouseLoc;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            _mouseLoc = e.Location;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int dx = e.Location.X - _mouseLoc.X;
                int dy = e.Location.Y - _mouseLoc.Y;
                this.Location = new Point(this.Location.X + dx, this.Location.Y + dy);
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            _mouseLoc = e.Location;
        }

        private void siticonePanel1_MouseDown(object sender, MouseEventArgs e)
        {
            _mouseLoc = e.Location;
        }

        private void siticonePanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void siticonePanel1_MouseUp(object sender, MouseEventArgs e)
        {
            _mouseLoc = e.Location;
        }

        private void siticonePanel1_MouseMove(object sender, MouseEventArgs e)
        {
            //int dx = e.Location.X - _mouseLoc.X;
            //int dy = e.Location.Y - _mouseLoc.Y;
            //this.Location = new Point(this.Location.X + dx, this.Location.Y + dy);
        }

        private void siticoneHtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void swapTranslation_Click(object sender, EventArgs e)
        {
            int tempIndex = comboSourceLang.SelectedIndex;
            comboSourceLang.SelectedIndex = comboTranLang.SelectedIndex;
            comboTranLang.SelectedIndex = tempIndex;
        }
    }
}
