using System.Management;
using System.Security.Principal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;


namespace EasySwitch
{
    internal class TrayAppContent : ApplicationContext
    {
        private NotifyIcon trayIcon;
        
        public TrayAppContent() 
        {
            trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "qucik switch man ",
                Visible = true,
                ContextMenuStrip = BuildMenu()
            };
        }

        private ContextMenuStrip BuildMenu()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("Enable Wi-Fi", null, (_, __) => ToggleAdapter("Wi-Fi", true));
            menu.Items.Add("Disable Wi-Fi", null, (_, __) => ToggleAdapter("Wi-Fi", false));

            menu.Items.Add(new ToolStripSeparator());

            menu.Items.Add("Enable Ethernet", null, (_, __) => ToggleAdapter("Ethernet", true));
            menu.Items.Add("Disable Ethernet", null, (_, __) => ToggleAdapter("Ethernet", false));


            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit", null, (_, __) => Exit());

            return menu;

        }



        


        private void ToggleAdapter(string adapterName, bool enable)
        {
            string action = enable ? "enable" : "disable";

            Process.Start(new ProcessStartInfo
            {
                FileName = "netsh",
                Arguments = $"interface set interface \"{adapterName}\" {action}",
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

       

        private void Exit()
        {
            trayIcon.Visible = false;
            Application.Exit();
        }
       


    }
    class NetworkAdapterInfo
    {
        public string Name { get; set; }
        public bool Enabled { get; set; }
    }

}
