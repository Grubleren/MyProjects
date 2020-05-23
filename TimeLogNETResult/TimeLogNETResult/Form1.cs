using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace TimeLogNETResult
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// It is assumed that the computer is switched on only once a day
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            StreamReader file = new StreamReader("C:/TimeLog/TimeLogNet.txt");

            string line;

            long seconds = 0;
            long startSeconds = 0;
            long totalTime = 0;
            int days = 0;
            bool readStart = true;

            while (!file.EndOfStream)
            {
                line = file.ReadLine();
                seconds = GetSecondsFromLine(line);
                if (readStart)
                {
                    readStart = false;
                    startSeconds = seconds;
                }

                else
                {
                    readStart = true;
                    totalTime += seconds - startSeconds;
                    days++;
                }
            }

            double hoursPerDayNominal = 7.4;
            int daysPerWeek = 4;

            double hoursPerDay = (double)(totalTime) / 3600 / days;
            double hoursPerWeek = hoursPerDay * daysPerWeek;
            
            textBox1.Text = hoursPerDay.ToString(".00");
            textBox2.Text = hoursPerWeek.ToString(".00");
            textBox3.Text = days.ToString();
            textBox4.Text = ((hoursPerDayNominal - hoursPerDay) * days).ToString(".00");
        }

        private long GetSecondsFromLine(string line)
        {
            //Start time: 01-09-2006 10:49:08
            line = line.Substring(line.IndexOf('-') + 1);
            line = line.Substring(line.IndexOf(' ') + 1);
            int hours = int.Parse(line.Substring(0, 2));
            int minutes = int.Parse(line.Substring(3, 2));
            int seconds = int.Parse(line.Substring(6, 2));
            return hours * 3600 + minutes * 60 + seconds;
        }
    }
}