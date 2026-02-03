using System.Collections.Generic;
using System.Windows;

namespace LinkedListCars
{
    public partial class MainWindow : Window
    {
        LinkedList<string> myCarCollection = new LinkedList<string>();

        public MainWindow()
        {
            InitializeComponent();
        }
        private void buttonAddFirst_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxCarName.Text))
            {
                myCarCollection.AddFirst(textBoxCarName.Text);
                showLinkedList();
            }
            else
                MessageBox.Show("Please enter a Car name");
        }

        private void buttonAddLast_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxCarName.Text))
            {
                myCarCollection.AddLast(textBoxCarName.Text);
                showLinkedList();
            }
            else
                MessageBox.Show("Please enter a Car name");
        }

        private void buttonAddBefore_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxCarName.Text) &&
                !string.IsNullOrEmpty(textBoxNodePosition.Text))
            {
                LinkedListNode<string> current = myCarCollection.Find(textBoxNodePosition.Text);

                if (current != null)
                {
                    myCarCollection.AddBefore(current, textBoxCarName.Text);
                    showLinkedList();
                }
                else
                    MessageBox.Show("Node not found");
            }
            else
                MessageBox.Show("Please enter a Car name and Node position");
        }

        private void buttonAddAfter_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxCarName.Text) &&
                !string.IsNullOrEmpty(textBoxNodePosition.Text))
            {
                LinkedListNode<string> current =
                    myCarCollection.Find(textBoxNodePosition.Text);

                if (current != null)
                {
                    myCarCollection.AddAfter(current, textBoxCarName.Text);
                    showLinkedList();
                }
                else
                    MessageBox.Show("Node not found");
            }
            else
                MessageBox.Show("Please enter a Car name and Node position");
        }
        
        private void buttonRemove_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBoxCarName.Text))
            {
                myCarCollection.Remove(textBoxCarName.Text);
                showLinkedList();
            }
            else
                MessageBox.Show("Please enter a Car name");
        }

        private void buttonClear_Click(object sender, RoutedEventArgs e)
        {
            myCarCollection.Clear();
            showLinkedList();
        }

        private void showLinkedList()
        {
            // clear input boxes and list box 
            listBoxOutput.Items.Clear();
            textBoxCarName.Clear();
            textBoxNodePosition.Clear();
            // display number of list nodes 
            textBoxNumOfNodes.Text = numberOfNodes().ToString();
            // display linked list 
            foreach (string car in myCarCollection)
                listBoxOutput.Items.Add(car);
        }

        private int numberOfNodes()
        {
            return myCarCollection.Count;
        }


    }
}
