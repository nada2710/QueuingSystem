using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QueuingSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            simulation = new Simulation();
            simulation.initialize();
            UpdateUI();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            simulation.Step();
            Log("Time = " + simulation.sim_time.ToString("F2"));

            if (simulation.next_event_type == 1)
                Log("Event: Arrival");
            else
                Log("Event: Departure");

            UpdateUI();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            simulation = new Simulation();
            simulation.initialize();

            textBox12.Clear(); 
            UpdateUI();
        }
    }
}
