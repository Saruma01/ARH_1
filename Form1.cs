using System;
using System.Net.NetworkInformation;
using System.Net;
using System.Windows.Forms;

namespace ARH1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Получаем IP-адреса из текстовых полей
                IPAddress beginIP = IPAddress.Parse(txtStartIP.Text);
                IPAddress endIP = IPAddress.Parse(txtEndIP.Text);

                // Вычисляем маску сети
                byte[] mask = CalculateNetworkMask(beginIP, endIP);
                IPAddress networkMask = new IPAddress(mask);
                txtNetworkMask.Text = networkMask.ToString();

                // Вычисляем адрес сети
                IPAddress networkAddress = CalculateNetworkAddress(beginIP, networkMask);
                txtNetworkAddress.Text = networkAddress.ToString();

                // Вычисляем broadcast адрес
                IPAddress broadcastAddress = CalculateBroadcastAddress(networkAddress, networkMask);
                txtBroadcastAddress.Text = broadcastAddress.ToString();

                // Получаем MAC-адрес
                txtMacAddress.Text = GetLocalMacAddress();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private byte[] CalculateNetworkMask(IPAddress beginIP, IPAddress endIP)
        {
            var begin = beginIP.GetAddressBytes();
            var end = endIP.GetAddressBytes();
            byte[] mask = new byte[4];

            bool edge = false;
            for (int i = 0; i < 4; i++)
            {
                for (byte b = 128; b >= 1; b /= 2)
                {
                    if (!edge && ((begin[i] & b) == (end[i] & b)))
                    {
                        mask[i] |= b;
                    }
                    else
                    {
                        edge = true;
                        mask[i] = (byte)(mask[i] & ~b);
                    }
                }
            }

            return mask;
        }

        private IPAddress CalculateNetworkAddress(IPAddress ip, IPAddress mask)
        {
            byte[] ipBytes = ip.GetAddressBytes();
            byte[] maskBytes = mask.GetAddressBytes();
            byte[] networkBytes = new byte[4];

            for (int i = 0; i < 4; i++)
            {
                networkBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
            }

            return new IPAddress(networkBytes);
        }

        private IPAddress CalculateBroadcastAddress(IPAddress networkAddress, IPAddress mask)
        {
            byte[] networkBytes = networkAddress.GetAddressBytes();
            byte[] maskBytes = mask.GetAddressBytes();
            byte[] broadcastBytes = new byte[4];

            for (int i = 0; i < 4; i++)
            {
                broadcastBytes[i] = (byte)(networkBytes[i] | ~maskBytes[i]);
            }

            return new IPAddress(broadcastBytes);
        }

        private string GetLocalMacAddress()
        {
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up && !nic.Description.Contains("Virtual"))
                {
                    return nic.GetPhysicalAddress().ToString();
                }
            }
            return "Не найден";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Пример начальных значений для тестирования
            txtStartIP.Text = "192.168.1.23";
            txtEndIP.Text = "192.168.1.25";
        }
    }
}