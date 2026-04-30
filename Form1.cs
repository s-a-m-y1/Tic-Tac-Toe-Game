using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using Button = System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace tic_tac_toe
{
    public partial class Form1 : Form
    {

        /// <summary>
       ///  step one pass to form data si counter game and turn  game and winner game and game over of the pass of  9   
       /// </summary
        //_______Enum_Swich_Players---------///
       enum En_Swich_Players 
        { E_PLayer_1_X ,  E_Player_2_O };
        //____________________///
        //_______Enum Game Inarge______//
        enum En_Game_Inarge 
        {E_Winner_Player_1_X , E_Draw, E_Winner_Player_2_O , E_InProgr  };
        //____________________///
        struct currently_This_Game
        {
            // step one pass 
            public bool GameOver;
            public En_Game_Inarge This_Game;
            public Int16 Couner;

        }
        // Global//
        //___________________________//
        currently_This_Game Inrage;
        En_Swich_Players Swich_Players;
        //___________________________//
        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {


        }
        //}

        // Color Winner Of The Button Pass Color IF Win;
        private void Pass_Color(Button B_A, Button B_B, Button B_C)
        {
            B_A.ForeColor = Color.GreenYellow;
            B_B.ForeColor = Color.GreenYellow;
            B_C.ForeColor = Color.GreenYellow;


            B_A.BackColor = Color.Black;
            B_B.BackColor = Color.Black;
            B_C.BackColor = Color.Black;

        

        }
        // End Game//
        void EndGame()
        {
            RestDe();
            Inrage.Couner = 0;
            Counte.Text = "";
            Turn.Text = "Game Over :) ";
            switch(Inrage.This_Game)
            {

                     case En_Game_Inarge.E_Winner_Player_1_X:// [ This Player One x Is Winner  ]
                    {
                        Win.Text = "Player 1 X";
                        break;
                    }
                    case En_Game_Inarge.E_Winner_Player_2_O://  [ This Player Two O Is Winner ]
                    {
                        Win.Text = "Player 2  ";
                        break;
                    }
                default:
                    {
                        Win.Text = "Draw ";// [ This Draw Players ]
                        break;
                    }
                      
            }
            MessageBox.Show("Wrong !", "Wrong !", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        // Cehck Winner //
        private bool Winner_Player(Button B_A, Button B_B, Button B_C)
        {
            
            if (B_A.Tag.ToString()!="?"&& B_A.Tag.ToString() == B_B.Tag.ToString() && B_A.Tag.ToString() == B_C.Tag.ToString())
            {
               
                Inrage.Couner++;
                Pass_Color(B_A, B_B, B_C);

                if (B_A.Tag.ToString() == "X")/// this is 3 Buttons Is X 
                {
                   
                    Inrage.This_Game = En_Game_Inarge.E_Winner_Player_1_X;             
                    Inrage.GameOver = true;
                    EndGame();
                    return true;

                }
                else/// this is 3 Buttons Is O
                {                    
                    Inrage.This_Game = En_Game_Inarge.E_Winner_Player_2_O;                
                    Inrage.GameOver = true;
                    EndGame();
                  
                    return true;

                }
            }
            else

            Inrage.GameOver = false;

            return false;

        }
        // Pass Buttons 
        void  Pass_Buttons()
        {
            //check Row1
            if (Winner_Player(button1, button2, button3))
                return;

            //check Row2
            if (Winner_Player(button4, button5, button6))
                return;

            //check Row3
            if (Winner_Player(button7, button8, button9))
                return;

            //checked cols
            //check col1
            if (Winner_Player(button1, button4, button7))
                return;

            //check col2
            if (Winner_Player(button2, button5, button8))
                return;

            //check col3
            if (Winner_Player(button3, button6, button9))
                return;

            //check Diagonal

            //check Diagonal1
            if (Winner_Player(button1, button5, button9))
                return;

            //check Diagonal2
            if (Winner_Player(button3, button5, button7))
                return;

        }

        // Chang Text//
        void Chang_Text(Button B )
        {
            // Swich players 
            if (B.Tag.ToString()=="?")
            {


                switch (Swich_Players)
                {
                    case En_Swich_Players.E_PLayer_1_X:
                        {
                            B.Text = "X";
                            Turn.Text = "Player One  ";
                          
                            
                            Swich_Players = En_Swich_Players.E_Player_2_O;
                            B.Tag = "X";
                            Inrage.Couner++;
                            Counte.Text = Inrage.Couner.ToString();
                            Pass_Buttons();

                            break;
                        }

                    case En_Swich_Players.E_Player_2_O:
                        {
                            B.Text = "O";
                            Turn.Text = "Player Two  ";
                            Inrage.Couner++;

                            Swich_Players = En_Swich_Players.E_PLayer_1_X;
                            B.Tag = "O";
                            Counte.Text = Inrage.Couner.ToString();
                            Pass_Buttons();
                            break;
                        }
                }

            }
            else
            {

                MessageBox.Show("Wrong !", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (Inrage.Couner == 9&&Inrage.This_Game== En_Game_Inarge.E_Draw)
            {

                //B.Text = "";
                Turn.Text = "Game Over ";
                Inrage.GameOver = true;
                Inrage.This_Game = En_Game_Inarge.E_Draw;
                EndGame();
              
            }

        }

        void RestartButton(Button B)
        {
            B.Text = "?";
            B.Tag = "?";
            B.ForeColor = Color.PaleTurquoise;
            B.BackColor = Color.Transparent;


        }
        void Desable(Button B)
        {
          B.Enabled= false;


        }
        void Enable(Button B)
        {
            B.Enabled = true;


        }

        void RestDe()
        {
            Desable(button1);
            Desable(button2);
            Desable(button3);
            Desable(button4);
            Desable(button5);
            Desable(button6);
            Desable(button7);
            Desable(button8);
            Desable(button9);
        }
        void RestEn()
        {
            Enable(button1);
            Enable(button2);
            Enable(button3);
            Enable(button4);
            Enable(button5);
            Enable(button6);
            Enable(button7);
            Enable(button8);
            Enable(button9);
        }
        void Rest()
        {

            RestEn();
            RestartButton(button1);
            RestartButton(button2);
            RestartButton(button3);
            RestartButton(button4);
            RestartButton(button5);
            RestartButton(button6);
            RestartButton(button7);
            RestartButton(button8);
            RestartButton(button9);
            Swich_Players = En_Swich_Players.E_PLayer_1_X;
            Inrage.This_Game = En_Game_Inarge.E_InProgr;
            Inrage.Couner = 0;
            Inrage.GameOver = false;
            Counte.Text = "0";
            Win.Text = "In Progress";
        }

        private void Full_Click(object sender, EventArgs e)
        {
            Button G = (Button)sender;
            Chang_Text(G);


        }

        private void restartgame_Click(object sender, EventArgs e)
        {
            Rest();
        }
    }

}
