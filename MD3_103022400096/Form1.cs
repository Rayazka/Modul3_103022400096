namespace MD3_103022400096
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            //Error Handling
            if(comboBox1.SelectedItem == null || comboBox2.SelectedItem == null ) {
                MessageBox.Show("Pilih satuan awal dan akhir terlebih dahulu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if(textBox1.Text == "") {
                MessageBox.Show("Masukkan nilai yang ingin dikonversi!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(!double.TryParse(textBox1.Text, out double inputSuhu)) {
                MessageBox.Show("Masukkan nilai yang valid!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string cbAwal = comboBox1.SelectedItem.ToString();
            string cbAkhir = comboBox2.SelectedItem.ToString();
            double celcius, farenheit, kelvin, reamur, hasil;
            
            celcius = 0;
            hasil = 0;

            switch (cbAwal) { 
                case "Celcius":
                    celcius = double.Parse(textBox1.Text);
                    if (cbAkhir == "Farenheit") {
                        hasil = (celcius * 9 / 5) + 32;
                    } else if (cbAkhir == "Kelvin") {
                        hasil = celcius + 273.15;
                    } else if (cbAkhir == "Reamur") {
                        hasil = celcius * 4 / 5;
                    }
                    break;
                case "Farenheit":
                    farenheit = double.Parse(textBox1.Text);
                    if (cbAkhir == "Celcius") {
                        hasil = (farenheit - 32) * 5 / 9;
                    } else if (cbAkhir == "Kelvin") {
                        hasil = (farenheit - 32) * 5 / 9 + 273.15;
                    } else if (cbAkhir == "Reamur") {
                        hasil = (farenheit - 32) * 4 / 9;
                    }
                    break;
                case "Kelvin":
                    kelvin = double.Parse(textBox1.Text);
                    if (cbAkhir == "Celcius") {
                        hasil = kelvin - 273.15;
                    } else if (cbAkhir == "Farenheit") {
                        hasil = (kelvin - 273.15) * 9 / 5 + 32;
                    } else if (cbAkhir == "Reamur") {
                        hasil = (kelvin - 273.15) * 4 / 5;
                    }
                    break;
                case "Reamur":
                    reamur = double.Parse(textBox1.Text);
                    if (cbAkhir == "Celcius") {
                        hasil = reamur * 5 / 4;
                    } else if (cbAkhir == "Farenheit") {
                        hasil = (reamur * 9 / 4) + 32;
                    } else if (cbAkhir == "Kelvin") {
                        hasil = (reamur * 5 / 4) + 273.15;
                    }
                    break;
            }

            switch (cbAkhir) { 
                case "Farenheit":
                    textBox2.Text = $"{hasil.ToString("0.##")} °F";
                    break;
                case "Kelvin":
                    textBox2.Text = $"{hasil.ToString("0.##")} K";
                    break;
                case "Reamur":
                    textBox2.Text = $"{hasil.ToString("0.##")} °R";
                    break;
                case "Celcius":
                    textBox2.Text = $"{hasil.ToString("0.##")} °C";
                    break;
            }

        }
    }
}
