using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace bilheteria
{
    public partial class Form1 : Form
    {
        string[,] poltronas = new string[15, 40];

        Button[,] botoes = new Button[15, 40];

        Button btnFaturamento;
        Label lblFaturamento;

        public Form1()
        {
            InitializeComponent();

            InicializarPoltronas();
            CriarInterface();
        }

        private void InicializarPoltronas()
        {
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 40; j++)
                {
                    poltronas[i, j] = "V";
                }
            }
        }

        private void CriarInterface()
        {
            for (int fileira = 0; fileira < 15; fileira++)
            {
                // Nome da fileira
                Label lblFileira = new Label();

                lblFileira.Text = "Fileira " + (fileira + 1);
                lblFileira.Location = new Point(10, 20 + fileira * 35);
                lblFileira.AutoSize = true;

                this.Controls.Add(lblFileira);

                // Criar as 40 cadeiras
                for (int poltrona = 0; poltrona < 40; poltrona++)
                {
                    Button btn = new Button();

                    btn.Size = new Size(25, 25);

                    btn.Location = new Point(
                        80 + poltrona * 27,
                        15 + fileira * 35
                    );

                    btn.Tag = new int[] { fileira, poltrona };

                    btn.Click += Botao_Click;

                    botoes[fileira, poltrona] = btn;

                    this.Controls.Add(btn);
                }
            }

            // Botão Faturamento
            btnFaturamento = new Button();

            btnFaturamento.Text = "Faturamento";
            btnFaturamento.Size = new Size(120, 35);
            btnFaturamento.Location = new Point(80, 560);

            btnFaturamento.Click += Faturamento_Click;

            this.Controls.Add(btnFaturamento);

            // Resultado
            lblFaturamento = new Label();

            lblFaturamento.Text =
                "Qtde de lugares ocupados: 0\r\n" +
                "Valor da bilheteria: R$ 0,00";

            lblFaturamento.Location = new Point(220, 560);
            lblFaturamento.AutoSize = true;

            this.Controls.Add(lblFaturamento);

            this.ClientSize = new Size(1200, 650);
        }


private void Botao_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            int[] posicao = (int[])btn.Tag;

            int fileira = posicao[0];
            int poltrona = posicao[1];

            // Verifica se a posição é válida
            if (fileira < 0 || fileira >= 15 ||
                poltrona < 0 || poltrona >= 40)
            {
                MessageBox.Show("Poltrona inválida.");
                return;
            }

            // Se estiver vaga
            if (poltronas[fileira, poltrona] == "V")
            {
                DialogResult resposta = MessageBox.Show(
                    "Sim = Inteira\nNão = Meia entrada\nCancelar = Voltar",
                    "Tipo de entrada",
                    MessageBoxButtons.YesNoCancel
                );

                if (resposta == DialogResult.Yes)
                {
                    poltronas[fileira, poltrona] = "I";

                    // Verde = Inteira
                    btn.BackColor = Color.Green;
                }
                else if (resposta == DialogResult.No)
                {
                    poltronas[fileira, poltrona] = "M";

                    // Amarelo = Meia
                    btn.BackColor = Color.Yellow;
                }
            }
            else if (poltronas[fileira, poltrona] == "I")
            {
                MessageBox.Show(
                    "Esta poltrona já está ocupada com entrada inteira."
                );
            }
            else if (poltronas[fileira, poltrona] == "M")
            {
                MessageBox.Show(
                    "Esta poltrona já está ocupada com meia entrada."
                );
            }
        }

        private void Faturamento_Click(object sender, EventArgs e)
        {
            int quantidade = 0;
            double total = 0;

            for (int fileira = 0; fileira < 15; fileira++)
            {
                for (int poltrona = 0; poltrona < 40; poltrona++)
                {
                    if (poltronas[fileira, poltrona] == "I")
                    {
                        quantidade++;
                        total += ObterPreco(fileira);
                    }
                    else if (poltronas[fileira, poltrona] == "M")
                    {
                        quantidade++;
                        total += ObterPreco(fileira) / 2;
                    }
                }
            }

            lblFaturamento.Text =
                "Qtde de lugares ocupados: " + quantidade +
                "\r\nValor da bilheteria: R$ " + total.ToString("N2");
        }

        private double ObterPreco(int fileira)
        {
            if (fileira <= 4)
            {
                return 50;
            }
            else if (fileira <= 9)
            {
                return 30;
            }
            else
            {
                return 15;
            }
        }




        private void Form1_Load(object sender, EventArgs e)
        {

        }

    }
}  





