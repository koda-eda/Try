using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace janken{
    public partial class Form1 : Form{
        private String playerhand = "";//playerの手
        private String computerhand = "";//computerの手
        private int winCount = 0;//勝ちカウント
        private int loseCount = 0;//負けカウント
        private int drawCount = 0;//引き分けカウント

        public Form1(){
            InitializeComponent();
        }

        //ボタンを押したらMessageBox.Showを表示
        private void button1_Click(object sender, EventArgs e){
            MessageBox.Show("アナタの手を選択してください");
        }
        //プレイヤーの手(グー)
        private void gu_Click(object sender, EventArgs e){
            playerhand = "グー";
            player.Text = playerhand;//playerhandに与えられた文字列を playerがTextで取得
        }
        //プレイヤーの手(チョキ)
        private void tyoki_Click(object sender, EventArgs e){
            playerhand = "チョキ";
            player.Text = playerhand;
        }
        //プレイヤーの手(パー)
        private void par_Click(object sender, EventArgs e){
            playerhand = "パー";
            player.Text = playerhand;
        }

    //勝敗の判定
        private void game_Click(object sender, EventArgs e){
            if (string.IsNullOrEmpty(playerhand)){/*IsNullOrEmptyはC#の組み込みメソッドで、
                                                  * 引数の文字列が null(値が未設定)か
                                                  * 空文字列("")かをチェックする*/
                MessageBox.Show("まず自分の手を選んでください。", "確認", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //"まず自分の手を選んでください。"...メッセージとして表示される内容
                //"確認"...メッセージボックスのタイトルバーに表示される文字
                //MessageBoxButtons.OK...表示するボタンの種類(今回はOKという名前のボタン)
                //MessageBoxIcon.Warning...アイコンの種類(警告、情報、エラーなど)

                return;//ここで処理を中断してgame_Clickメソッドから抜ける


                //コンピューターの手をランダム生成
                string[] comphand = { "グー", "チョキ", "パー" };
                Random rand = new Random();
                computerhand = comphand[rand.Next(comphand.Length)];
                computer.Text = computerhand;

                // 勝敗判定
                string result = Judge(playerhand, computerhand);

                //TextBoxに勝敗を表示
                judge.Text = result;

                //勝敗カウント
                if (result == "アナタの勝ち"){
                    winCount++;
                }else if (result == "コンピューターの勝ち"){
                    loseCount++;
                }else drawCount++;

                //結果メッセージ表示
                MessageBox.Show(result);

                // 勝敗判定のメソッド




                if (player == computer)
                {
                    MessageBox.Show("引き分け");
                }

                if ((playerhand == "グー" && computerhand == "チョキ") ||
                    (playerhand == "チョキ" && computerhand == "パー") ||
                    (playerhand == "パー" && computerhand == "グー"))
                {
                    MessageBox.Show("アナタの勝ち");
                }
                else
                {
                    MessageBox.Show("コンピューターの勝ち");
                }


                
            }



            }
        // 勝敗判定
        private void judge_TextChanged(object sender, EventArgs e){
            /*if (player == computer){
              MessageBox.Show("引き分け");
            }

            if ((playerhand == "グー" && computerhand == "チョキ") ||
                (playerhand == "チョキ" && computerhand == "パー") ||
                (playerhand == "パー" && computerhand == "グー")){
                MessageBox.Show("アナタの勝ち"); 
            }else{
                MessageBox.Show("コンピューターの勝ち"); 
            }*/
        }

        private void once_again_Click(object sender, EventArgs e){
            playerhand = "";
            player.Clear();
            computer.Clear();
            judge.Text = "もう一度挑戦！";
        }

        private void end_Click(object sender, EventArgs e){
            Application.Exit();
        }

        private void computer_TextChanged(object sender, EventArgs e)
        {

        }

        private void record_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
    
    //TextBoxのサイズ変更したい場合は、プロパティのMultilineをTrueにしてから数値を入力する
    /*Visual Studio でツールボックスのアイテムをダブルクリックした時に
     * 自動で生成される「イベントハンドラーの雛形コード」が不要だった場合、
     * イベントの紐付けを解除してからコードを削除した方がいい
     * 手順①デザイナー画面でアイテムを選択
     * 手順②プロパティウィンドウ → 雷マーク（イベント）タブ をクリック
     * 手順③対象のイベント（例：Click）の横にある メソッド名 を消す
     * 手順④Enter で確定するとイベントの紐付けが解除されるのでそれからコードを削除*/
    /*MessageBox.Show(
        "本文",                   // メッセージとして表示される内容
        "タイトル",               // メッセージボックスのタイトルバーに表示される文字
        MessageBoxButtons.OK,     // 表示するボタンの種類
        MessageBoxIcon.Warning    // アイコンの種類（警告、情報、エラーなど）
    );
    */
}
