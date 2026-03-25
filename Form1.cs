using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;//libreria para establecer  la comunicacion
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Drawing.Text;

namespace _3N_LDST_williamGutierrez_07.c_
{
    public partial class Form1 : Form
    {
        public SerialPort ArdunoPort
        {
            get;
        }
        public Form1()
        {

            InitializeComponent();
            //Configuracion inicial de Arduino
            ArdunoPort = new System.IO.Ports.SerialPort();
            ArdunoPort.PortName = "COM12";//checar en su equipo
            ArdunoPort.BaudRate = 9600;
            ArdunoPort.Open();
            this.FormClosing += cerrandoForm1;
            this.BtnApagado.Click += BtnApagado_Click;
            this.BtnEncender.Click += BtnEncender_Click;
        
        }
        private void cerrandoForm1(object sender, EventArgs e)
        {
            //cerrando comunicacion Ardunio
            if (ArdunoPort.IsOpen)
            {
                ArdunoPort.Close();
            }
             
        }

        private void BtnEncender_Click(object sender, EventArgs e)
        {
            ArdunoPort.Write("b");
        }

        private void BtnApagado_Click(object sender, EventArgs e)
        {
            ArdunoPort.Write("a");
        }
    }
}
