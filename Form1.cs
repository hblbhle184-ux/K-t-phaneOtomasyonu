using Newtonsoft;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;

namespace KütüphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        List<Kütüphane> kitapListesi = new List<Kütüphane>();
        string dosyaYolu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "kitaplar.json");
        class Kütüphane
        {
            public string KitapAdi { get; set; }
            public string KitapYazari { get; set; }
            public int KitapSayfasi { get; set; }

            public string KitapTuru { get; set; }
            public long BarkodNo { get; set; }
        }

        private void GridGuncelle()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = kitapListesi;
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
            if (File.Exists(dosyaYolu))
            {
                string mevcutJson = File.ReadAllText(dosyaYolu);
                kitapListesi = JsonConvert.DeserializeObject<List<Kütüphane>>(mevcutJson);
                GridGuncelle();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                Kütüphane ktp = new Kütüphane()
                {
                    KitapAdi = textBox1.Text,
                    KitapYazari = textBox2.Text,
                    KitapSayfasi = Convert.ToInt32(textBox3.Text),
                    KitapTuru = comboBox1.SelectedItem?.ToString(),
                    BarkodNo = long.Parse(richTextBox1.Text)
                };

                kitapListesi.Add(ktp);

                string json = JsonConvert.SerializeObject(kitapListesi, Formatting.Indented);
                File.WriteAllText(dosyaYolu, json);

                GridGuncelle();
                MessageBox.Show("Kitap Belgelerim klasörüne kaydedildi!");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                richTextBox1.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult onay = MessageBox.Show("Seçili kitabı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo);

                if (onay == DialogResult.Yes)
                {
                    Kütüphane seciliKitap = (Kütüphane)dataGridView1.SelectedRows[0].DataBoundItem;

                    kitapListesi.Remove(seciliKitap);

                    string guncelJson = JsonConvert.SerializeObject(kitapListesi, Formatting.Indented);
                    File.WriteAllText(dosyaYolu, guncelJson);

                    GridGuncelle();

                    MessageBox.Show("Kitap başarıyla silindi.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz satırı seçin.");
            }
        }
    }
}
