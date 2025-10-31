using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1{
    //Form1クラスはWindowsForms(画面)を表す
    //partialはForm1クラスが複数のファイル(Form1.cs と Form1.Designer.cs)に分かれていることを示す
    public partial class Form1 : Form{
        private String selectedOperator = "";//selectedOperatorは現在選ばれている演算子を一時的に保存する変数

        public Form1(){
//自動生成コードを呼び出して、フォーム上のボタン・テキストボックスなどを初期化する
            InitializeComponent();
          
        }

        private void button2_Click(object sender, EventArgs e){//演算子ボタンのクリックイベント
            selectedOperator = "+";// 演算子を「+」に設定
            MessageBox.Show("演算子 '+' が選択されました。");//選択した演算子をユーザーに表示
            textBox2.Focus(); // 次の入力欄へフォーカスを移す
        }
        private void b3_Click(object sender, EventArgs e){
            selectedOperator = "-";// 演算子を「-」に設定
            MessageBox.Show("演算子 '-' が選択されました。");
            textBox2.Focus(); // 次の入力欄へフォーカスを移す
        }
        private void b4_Click(object sender, EventArgs e){
            selectedOperator = "*";// 演算子を「*」に設定
            MessageBox.Show("演算子 '*' が選択されました。");
            textBox2.Focus(); // 次の入力欄へフォーカスを移す
        }
        private void b5_Click(object sender, EventArgs e){
            selectedOperator = "/";// 演算子を「/」に設定
            MessageBox.Show("演算子 '/' が選択されました。");
            textBox2.Focus(); // 次の入力欄へフォーカスを移す
        }
        private void b6_Click(object sender, EventArgs e){
            selectedOperator = "%";// 演算子を「%」に設定
            MessageBox.Show("演算子 '%' が選択されました。");
            textBox2.Focus(); // 次の入力欄へフォーカスを移す
        }

        //ボタンのクリックイベント
        //button1ボタンがクリックされたときに呼び出されるメソッド
        private void button1_Click(object sender, EventArgs e){
            //object sender...イベントを発生させたオブジェクト(この場合はbutton1)
            //EventArgs e...イベントに関する追加情報(ここでは特に使われていない)

            double n1, n2;
            if (double.TryParse(textBox1.Text, out n1) && double.TryParse(textBox2.Text, out n2)){
                //textBox1とtextBox2の入力文字列をdouble型に変換しようとしてる
                //TryParseは変換が成功すればtrue,失敗すればfalseを返す
                //両方とも数値に変換できた場合のみ、次の処理に進む
                //どちらかでも変換に失敗した場合は、エラー表示される

                double result = 0;//計算結果を一時的に格納する変数

                switch (selectedOperator){
                    case "+":result = n1 + n2;
                        break;
                    case "-":result = n1 - n2;
                        break;
                    case "*":result = n1 * n2;
                        break;
                    case "/":
                        if(n2 != 0){//n2が0でなければ
                            result = n1 / n2;
                        }
                        else{//n2が0ならばエラーで、MessageBox.Show("0では割れません") で警告を表示し、return で処理を中断する
                            MessageBox.Show("0では割れません");
                            return;
                        }
                        break;
                    case "%":
                        if (n2 != 0){//n2が0でなければ
                            result = n1 % n2;
                        }else{//n2が0ならばエラーで、MessageBox.Show("0では割れません") で警告を表示し、return で処理を中断する
                            MessageBox.Show("0では割れません");
                            return;
                        }
                        break;
                    default://selectedOperatorに有効な演算子が設定されていない場合の処理
                        MessageBox.Show("演算子を選択してください");
                        return;
                }
                textBox3.Text = result.ToString();//計算結果を文字列に変換して textBox3 に表示
            }else{
                MessageBox.Show("数値を入力してください");
            }
        }



        //ラベルをクリックしたときの動作
        private void label1_Click(object sender, EventArgs e){
            label1.Text = textBox1.Text;
            MessageBox.Show("入力数字は" + textBox1 + "です");
        }

        private void label2_Click(object sender, EventArgs e){
            label2.Text = textBox2.Text;
            MessageBox.Show("入力数字は" + textBox2 + "です");
        }


        private void textBox1_TextChanged(object sender, EventArgs e){
            String input= textBox1.Text.Trim();
            //_から後のTextChangedは_より前の名前が付いたオブジェクトのTextが変更された(Changed)時のイベントを表す
            //イベントドリブンとは、イベントハンドラーを書いておいて、イベントが発生した時の動きを書いておく開発アプローチ(手法)のこと

           
            // 空文字や空白のみの場合
            if (string.IsNullOrEmpty(input)){
                return; // 空欄は何もしない
            }

            // 数値に変換できるか確認
            if (!double.TryParse(input, out double value)){
                // メッセージを表示
                MessageBox.Show("数値を入力してください", "入力エラー",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // 入力欄の内容を消す
                textBox1.Clear();

                // フォーカスを戻す
                textBox1.Focus();

                return;
            }
            double n1 = double.Parse(textBox1.Text);//double.Parse(textBox1.Text);をdoubleの「n1」に代入
            label1.Text = "入力数字は" + textBox1.Text + "です";
        }

        private void textBox2_TextChanged(object sender, EventArgs e){
            String input2 = textBox2.Text.Trim();

            // 空文字や空白のみの場合
            if (string.IsNullOrEmpty(input2)){
                return; // 空欄は何もしない
            }

            // 数値に変換できるか確認
            if (!double.TryParse(input2, out double value)){
                // メッセージを表示
                MessageBox.Show("数値を入力してください", "入力エラー",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // 入力欄の内容を消す
                textBox2.Clear();

                // フォーカスを戻す
                textBox2.Focus();

                return;
            }
            double n2 = double.Parse(textBox2.Text);
            label2.Text = "入力数字は" + textBox2.Text + "です";
        }

        //デザインに配置するツールボックスのアイテムについて
        //アイテムのサイズを変えたい時は、アイテムのプロパティのAutoSizeをfalseにし、Width: 120、Height: 40など、好きなサイズを数値で指定する
        //アイテムの名前を変えたい時は、アイテムのプロパティのTextの項目で付けたい名前を入力する
        //コード入力時のメソッドの名前は、アイテムのプロパティのNameの項目で付けたい名前を入力する
/*Form1.Designer.cs は、**Visual Studio が自動生成する「裏側のコードファイル」
 * ユーザーがWindowsフォームのデザイン画面（ボタンやテキストボックスを置く画面）で操作した内容を
 * C# コードとして保存しているファイル*/

        
  }
 }
