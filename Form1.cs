using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.IO;


namespace EncryptionToyProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonGenerateNewKeyPairs_Click(object sender, EventArgs e)
        {
            buttonGenerateNewKeyPairs.Enabled = false;
            try
            {
                //Generate a public/private key pair.
                using (RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(512))
                {
                    string keyPub = RSA.ToXmlString(false);
                    string keyPubPriv = RSA.ToXmlString(true);
                    long ticks = DateTime.Now.Ticks;

                    System.IO.StreamWriter file1 = new System.IO.StreamWriter(".\\keyPub-" + ticks + ".txt");
                    file1.WriteLine(keyPub);
                    file1.Close();

                    System.IO.StreamWriter file2 = new System.IO.StreamWriter(".\\keyPubPriv-" + ticks + ".txt");
                    file2.WriteLine(keyPubPriv);
                    file2.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error Generating Keys", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonGenerateNewKeyPairs.Enabled = true;
            }
        }

        private void buttonLoadKeyPair_Click(object sender, EventArgs e)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;
            DialogResult result = dialog.ShowDialog(this);
            if (result == DialogResult.OK)
            {

               
                try
                {
                    StreamReader reader = new StreamReader(dialog.FileName);
                    string publicPrivateKeyXML = reader.ReadToEnd();
                    rsa.FromXmlString(publicPrivateKeyXML);
                    reader.Close();
                    MessageBox.Show("Keys opened successfully!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("This does not appear to be a valid keyfile or it was not able to be accssed: \n\n" + ex.ToString(), "Unable to open key file.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }            
        }

        private void buttonLoadX509_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Multiselect = false;
            DialogResult result = dialog.ShowDialog(this);
            if (result == DialogResult.OK)
            {

                X509Certificate2 myCertificate;
                try
                {
                    myCertificate = new X509Certificate2(dialog.FileName);
                    RSACryptoServiceProvider rsaObj;
                    if (myCertificate.HasPrivateKey)
                    {
                        rsaObj = (RSACryptoServiceProvider)myCertificate.PrivateKey;
                        MessageBox.Show("Keys opened successfully!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Private key not contained within certificate.", "Invalid Key File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("This does not appear to be a valid keyfile or it was not able to be accssed: \n\n" + ex.ToString(), "Unable to open key file.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonGenerateX509_Click(object sender, EventArgs e)
        {
            MessageBox.Show("I never finished this.  Just use MakeCert.exe  ;-) \n\n.", "Oops", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
