using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LR2.ModelData;
using LR2.UserElement;

namespace LR2
{
   
    public partial class Form1 : Form
    {
        private enum SvipeType
        {
            Left,
            Right
        }
        private Model1 model = new Model1();
        private List<Product> products = new List<Product>();
        private int SvipeID;
        public Form1()
        {
            InitializeComponent();
            Loadproducts();
            CreateTile();
        }

        private void Loadproducts()
        {
            products.Clear();
            SvipeID = 0;
            products = model.Product.ToList();
        }

        private void SetTextLabel()
        {
            if (products.Count != 0)
            {
                labelCount.Text = products.Count >= 6 ?
                    $"с {SvipeID + 1} по {SvipeID + 6} из {products.Count} Товаров" :
                    $"с 1 по {products.Count} Товаров";
            }
            else
            {
                labelCount.Text = $"с 0 из {products.Count} Товаров";
            }
        }
        private void CreateTile()
        {
            FLPTile.Controls.Clear();
            SetTextLabel();
            for (int i = 0; i < 6; i++) 
            {
                if (products.Count > i)
                {
                    int count = i + SvipeID;
                    UserTile tile = new UserTile(products[count]);
                    FLPTile.Controls.Add(tile);
                }
            }
        }

        private void Search()
        {
            products.Clear ();
            SvipeID = 0;
            products = model.Product.Where(x => x.Title.Contains(textBoxSearch.Text)).ToList();
            labelNorthing.Visible = products.Count == 0 ? true : false;
            CreateTile();
        }

        private void Svipe(SvipeType svipeType)
        {
            if (svipeType == SvipeType.Left && 
                SvipeID != 0)
            {
                SvipeID--; 
                CreateTile();
            }
            if (svipeType == SvipeType.Right &&
                SvipeID + 5 < products.Count - 1)
            {
                SvipeID++;
                CreateTile();
            }
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonLeftx2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
                Svipe(SvipeType.Left);
        }

        private void buttonLeft_Click(object sender, EventArgs e)
        {
            Svipe(SvipeType.Left);
        }

        private void buttonRightx2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 6; i++)
                Svipe(SvipeType.Right);
        }

        private void buttonRight_Click(object sender, EventArgs e)
        {
            Svipe(SvipeType.Right);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            Search();
        }

        private void FLPTile_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
