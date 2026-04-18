namespace dia17._04
{
    using MQTTnet;
    using MQTTnet.Client;
    using MQTTnet.Server;
    using Newtonsoft.Json;
    using System.Text;

    public partial class Form1 : Form
    {
        private IMqttClient clienteMqtt;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblTemperatura_Click(object sender, EventArgs e)
        {

        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            var fabrica = new MqttFactory();
            clienteMqtt = fabrica.CreateMqttClient();

            // Evento que recebe mensagens
            clienteMqtt.ApplicationMessageReceivedAsync += eMensagem =>
            {
                // Converte mensagem para texto
                string mensagem = Encoding.UTF8.GetString(eMensagem.ApplicationMessage.PayloadSegment);

                // Converte JSON para objeto
                DadosMqtt dados = JsonConvert.DeserializeObject<DadosMqtt>(mensagem);

                // Atualiza tela
                Invoke((MethodInvoker)delegate
                {
                    lblContador.Text = dados.contador.ToString();
                    lblTemperatura.Text = dados.temperatura.ToString();
                });

                return System.Threading.Tasks.Task.CompletedTask;
            };

            // Configuração de conexão
            var opcoes = new MqttClientOptionsBuilder()
                .WithTcpServer(txtBroker.Text, int.Parse(txtPorta.Text))
                .Build();

            // Conecta
            await clienteMqtt.ConnectAsync(opcoes);

            // Assina o tópico
            await clienteMqtt.SubscribeAsync(txtTopico.Text);

        }
        public class DadosMqtt
        {
            public int contador { get; set; }
            public double temperatura { get; set; }
        }
    }
}
