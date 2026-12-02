using ACCOOLMENU;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        methods? m;
        Entity localPlayer = new Entity();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;
            m = new methods();

            localPlayer = m.ReadLocalPlayer();

            int i = 0;
        }
    }
}
