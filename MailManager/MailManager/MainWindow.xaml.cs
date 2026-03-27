using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MahApps.Metro.Controls;

namespace MailManager
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : MetroWindow
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			using var email = new MimeMessage();

			email.From.Add(new MailboxAddress("User A", "a@test.test"));
			email.To.Add(new MailboxAddress("User B", "b@test.test"));


			email.Subject = "Test Email";
			email.Body = new TextPart(MimeKit.Text.TextFormat.Plain)
			{
				Text = File.ReadAllText(@"C:\temp\B64ac37590000\B64ac37590000.mml")
			};

			using var smtp = new SmtpClient();
			smtp.Connect("127.0.0.1", 25, false);
			// Note: only needed if the SMTP server requires authentication
			//smtp.Authenticate("api", "your_api_token");

			smtp.Send(email);
			smtp.Disconnect(true);
		}
	}
}
