using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem
{
    public static class Helpers
    {

        public static void openForm(Form parent, Form child)
        {
            child.FormClosed += (s, args) => parent.Show();
            child.Show();
            parent.Hide();
        }
    }
}
