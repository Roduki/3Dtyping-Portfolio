using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Xml.Serialization;
using System.IO;
using UnityEngine.SceneManagement;

public struct Word
{
    public string Japanease;
    public string Kana;
}

public class XmlData
{
    public List<int> ScoreRankingArray;
}

public class GameDirector : MonoBehaviour
{

    Word[] array;
    System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
    int typingword = 0;
    int typingindex = 0;
    public int start = 0;
    bool ltu;
    int i = 0;
    int aa = 0;
    double miss = 0;
    double succes = 0;
    bool bgm = true;
    bool yomikata2 = true;

    GameObject jp;
    GameObject kana;
    GameObject scoreboard;
    GameObject time;
    GameObject damagecolor;
    ball ball;
    SendScore SendScore;
    AudioSource audioSource;
    AudioSource audioSource2;
    Rigidbody Sphere;
    public InputField inputField;
    public GameObject fieldObject;
    GameObject restart;
    GameObject misstype;
    GameObject succestype;
    GameObject succesrate;
    GameObject yomi;


    public AudioClip sound1;
    public AudioClip sound2;
    public AudioClip sound3;
    public AudioClip sound4;
    public AudioClip sound5;
    public AudioClip sound6;
    public AudioClip sound7;

    //static bool SaveFlag = true;

    //public int f;

    public int score = 0;

    public bool SmartPhoneMode2 = false;
    public bool SmartPhoneModeRome2 = false;
    public bool Endless2 = false;

    public string mode = "pc";

    public float SoundAmounts2 = 1.0F;


    List<Word> Log = new List<Word>();


    public GameObject[] lifeArray = new GameObject[3];
    private int lifePoint = 3;

    Image img;


    public System.TimeSpan ts;

    //XmlData data = new XmlData();
    //XmlData data;


    // Start is called before the first frame update
    void Start()
    {
        //if (SaveFlag == true)
        //{
        //    Debug.Log("a");
        //    data = new XmlData();
        //    data.ScoreRankingArray = new List<int>();
        //    SaveFlag = false;
        //}
        //else
        //{
        //   data  = ScoreLoad();
        //}
        //    //data.ScoreRankingArray = new List<int>();
            //SavesScore();

        this.jp = GameObject.Find("jp");
        this.kana = GameObject.Find("kana");
        this.scoreboard = GameObject.Find("scoreboard");
        this.time = GameObject.Find("time");
        this.damagecolor = GameObject.Find("damagecolor");
        var Ball = GameObject.Find("Sphere");
        ball = Ball.GetComponent<ball>();
        this.restart = GameObject.Find("restart");
        this.misstype = GameObject.Find("misstype");
        this.succestype = GameObject.Find("succestype");
        this.succesrate = GameObject.Find("succesrate");
        this.yomi = GameObject.Find("yomi");
        SendScore = GameObject.Find("DataSend").GetComponent<SendScore>();

        fieldObject = GameObject.Find("InputField");

        this.Sphere = this.GetComponent<Rigidbody>();

        audioSource = GetComponent<AudioSource>();
        audioSource2 = GetComponent<AudioSource>();

        img = this.damagecolor.GetComponent<Image>();
        img.color = Color.clear;

        SmartPhoneMode2 = Toggle.GetMode();
        SmartPhoneModeRome2 = ToggleRome.GetModeRome();
        bgm = bgmOnOff.Getbgm();

        SoundAmounts2 = SoundAmount.GetSoundAmount();

        Endless2 = endless.GetModeEndless();
        yomikata2 = Yomi.Getyomikata();

        inputField = GameObject.Find("InputField").GetComponent<InputField>();

        if (SmartPhoneMode2 == false && SmartPhoneModeRome2 == false)
        {
            fieldObject.SetActive(false);
        }

        restart.SetActive(false);

        //score = new int();

        if (SmartPhoneMode2 == true)
        {
            mode = "phonejp";
            this.kana.GetComponent<Text>().text = "タップでスタート";
        }
        else if (SmartPhoneModeRome2 == true)
        {
            mode = "phonerome";
            this.kana.GetComponent<Text>().text = "タップでスタート";
        }
        else
        {
            mode = "pc";
        }

        this.array = new Word[]
        {
            new Word { Japanease = "魚", Kana = "さかな"},
            new Word { Japanease = "漬物", Kana = "つけもの" },
            new Word { Japanease = "ちくわ", Kana = "ちくわ" },
            new Word { Japanease = "社会", Kana = "しゃかい" },
            new Word { Japanease = "おはよう", Kana = "おはよう" },
            new Word { Japanease = "ばなな", Kana = "ばなな" },
            new Word { Japanease = "さようなら", Kana = "さようなら" },
            new Word { Japanease = "桜", Kana = "さくら" },
            new Word { Japanease = "アイスクリーム", Kana = "あいすくりーむ" },
            new Word { Japanease = "邪悪", Kana = "じゃあく"},
            new Word { Japanease = "明日", Kana = "あした" },
            new Word { Japanease = "遊びましょう", Kana = "あそびましょう"},
            new Word { Japanease = "こんにちは", Kana = "こんにちは" },
            new Word { Japanease = "春", Kana = "はる" },
            new Word { Japanease = "平安京", Kana = "へいあんきょう" },
            new Word { Japanease = "あったかい", Kana = "あったかい" },
            new Word { Japanease = "落下", Kana = "らっか" },
            new Word { Japanease = "かに", Kana = "かに" },
            new Word { Japanease = "察し", Kana = "さっし" },
            new Word { Japanease = "スイッチ", Kana = "すいっち" },
            new Word { Japanease = "ボッチャ", Kana = "ぼっちゃ" },
            new Word { Japanease = "お茶", Kana = "おちゃ" },
            new Word { Japanease = "チーカマ", Kana = "ちーかま" },
            new Word { Japanease = "雪だるま", Kana = "ゆきだるま" },
            new Word { Japanease = "すべり台", Kana = "すべりだい" },
            new Word { Japanease = "お金", Kana = "おかね" },
            new Word { Japanease = "パソコン", Kana = "ぱそこん"},
            new Word { Japanease = "お豆", Kana = "おまめ" },
            new Word { Japanease = "ジュース", Kana = "じゅーす"},
            new Word { Japanease = "発見", Kana = "はっけん" },
            new Word { Japanease = "あれは何", Kana = "あれはなに" },
            new Word { Japanease = "スマートフォン", Kana = "すまーとふぉん" },
            new Word { Japanease = "バッファロー", Kana = "ばっふぁろー" },
            new Word { Japanease = "東西南北", Kana = "とうざいなんぼく" },
            new Word { Japanease = "プログラム", Kana = "ぷろぐらむ" },
            new Word { Japanease = "旅行", Kana = "りょこう" },
            new Word { Japanease = "帰省中", Kana = "きせいちゅう" },
            new Word { Japanease = "昆虫", Kana = "こんちゅう" },
            new Word { Japanease = "虫", Kana = "むし" },
            new Word { Japanease = "動物", Kana = "どうぶつ" },
            new Word { Japanease = "図鑑", Kana = "ずかん" },
            new Word { Japanease = "誕生日", Kana = "たんじょうび" },
            new Word { Japanease = "引っ越し", Kana = "ひっこし" },
            new Word { Japanease = "学校", Kana = "がっこう" },
            new Word { Japanease = "保育園", Kana = "ほいくえん" },
            new Word { Japanease = "楽しい", Kana = "たのしい" },
            new Word { Japanease = "マウス", Kana = "まうす" },
            new Word { Japanease = "こたつ", Kana = "こたつ" },
            new Word { Japanease = "お布団", Kana = "おふとん" },
            new Word { Japanease = "警察署", Kana = "けいさつしょ" },
            new Word { Japanease = "交番", Kana = "こうばん" },
            new Word { Japanease = "歌", Kana = "うた" },
            new Word { Japanease = "音楽", Kana = "おんがく" },
            new Word { Japanease = "理科", Kana = "りか" },
            new Word { Japanease = "科学", Kana = "かがく" },
            new Word { Japanease = "計算", Kana = "けいさん" },
            new Word { Japanease = "大会", Kana = "たいかい" },
            new Word { Japanease = "ゲーム", Kana = "げーむ" },
            new Word { Japanease = "お母さん", Kana = "おかあさん" },
            new Word { Japanease = "お父さん", Kana = "おとうさん" },
            new Word { Japanease = "四季折々", Kana = "しきおりおり" },
            new Word { Japanease = "偽物", Kana = "にせもの" },
            new Word { Japanease = "ティッシュ", Kana = "てぃっしゅ" },
            new Word { Japanease = "アニメ", Kana = "あにめ" },
            new Word { Japanease = "暇人", Kana = "ひまじん" },
            new Word { Japanease = "歯", Kana = "は" },
            new Word { Japanease = "喜怒哀楽", Kana = "きどあいらく" },
            new Word { Japanease = "うれしい", Kana = "うれしい" },
            new Word { Japanease = "にゃんこ", Kana = "にゃんこ"},
            new Word { Japanease = "百鬼夜行", Kana = "ひゃっきやこう"},
            new Word { Japanease = "白夜", Kana = "びゃくや"},
            new Word { Japanease = "焼きとり", Kana = "やきとり"},
            new Word { Japanease = "とりつくね", Kana = "とりつくね"},
            new Word { Japanease = "重いマウス", Kana = "おもいまうす"},
            new Word { Japanease = "メガネ", Kana = "めがね"},
            new Word { Japanease = "言葉", Kana = "ことば"},
            new Word { Japanease = "国", Kana = "くに"},
            new Word { Japanease = "寒い", Kana = "さむい"},
            new Word { Japanease = "地球温暖化", Kana = "ちきゅうおんだんか"},
            new Word { Japanease = "恐怖", Kana = "きょうふ"},
            new Word { Japanease = "愛想笑い", Kana = "あいそうわらい"},
            new Word { Japanease = "幸せ", Kana = "しあわせ"},
            new Word { Japanease = "気団", Kana = "きだん"},
            new Word { Japanease = "最大公約数", Kana = "さいだいこうやくすう"},
            new Word { Japanease = "星", Kana = "ほし"},
            new Word { Japanease = "優しさ", Kana = "やさしさ"},
            new Word { Japanease = "勉強", Kana = "べんきょう"},
            new Word { Japanease = "リセット", Kana = "りせっと"},
            new Word { Japanease = "声", Kana = "こえ"},
            new Word { Japanease = "相対性理論", Kana = "そうたいせいりろん"},
            new Word { Japanease = "笑い", Kana = "わらい"},
            new Word { Japanease = "寂しい", Kana = "さびしい"},
            new Word { Japanease = "歯車", Kana = "はぐるま"},
            new Word { Japanease = "存在", Kana = "そんざい"},
            new Word { Japanease = "証明", Kana = "しょうめい"},
            new Word { Japanease = "期待", Kana = "きたい"},
            new Word { Japanease = "時間", Kana = "じかん"},
            new Word { Japanease = "平等", Kana = "びょうどう"},
            new Word { Japanease = "公平", Kana = "こうへい"},
            new Word { Japanease = "騒音", Kana = "そうおん"},
            new Word { Japanease = "足", Kana = "あし"},
            new Word { Japanease = "気持ち", Kana = "きもち"},
            new Word { Japanease = "馬耳東風", Kana = "ばじとうふう"},
            new Word { Japanease = "ふりこ", Kana = "ふりこ"},
            new Word { Japanease = "プラスチック", Kana = "ぷらすちっく"},
            new Word { Japanease = "約束", Kana = "やくそく"},
            new Word { Japanease = "今", Kana = "いま"},
            new Word { Japanease = "宇宙", Kana = "うちゅう"},
            new Word { Japanease = "月面探査機", Kana = "げつめんたんさき"},
            new Word { Japanease = "望遠鏡", Kana = "ぼうえんきょう"},
            new Word { Japanease = "プロダクト", Kana = "ぷろだくと"},
            new Word { Japanease = "黄金", Kana = "おうごん"},
            new Word { Japanease = "未来", Kana = "みらい"},
            new Word { Japanease = "不動心", Kana = "ふどうしん"},
            new Word { Japanease = "平和", Kana = "へいわ"},
            new Word { Japanease = "安心", Kana = "あんしん"},
            new Word { Japanease = "安全", Kana = "あんぜん"},
            new Word { Japanease = "エネルギー", Kana = "えねるぎー"},
            new Word { Japanease = "終焉", Kana = "しゅうえん"},
            new Word { Japanease = "核融合", Kana = "かくゆうごう"},
            new Word { Japanease = "環境問題", Kana = "かんきょうもんだい"},
            new Word { Japanease = "水不足", Kana = "みずぶそく"},
            new Word { Japanease = "優柔不断", Kana = "ゆうじゅうふだん"},
            new Word { Japanease = "苦情", Kana = "くじょう"},
            new Word { Japanease = "有言実行", Kana = "ゆうげんじっこう"},
            new Word { Japanease = "おさらい", Kana = "おさらい"},
            new Word { Japanease = "根気", Kana = "こんき"},
            new Word { Japanease = "前言撤回", Kana = "ぜんげんてっかい"},

        };

    }

    // Update is called once per frame
    void Update()
    {
        if (start == 0)
        {
            if (SmartPhoneMode2 == false && SmartPhoneModeRome2 == false)
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    typingword = Random.Range(0, this.array.Length);
                    ++start;
                    this.kana.GetComponent<Text>().text = "";
                    if (Endless2 == false)
                    {
                        sw.Reset();
                        sw.Start();
                    }
                }
            }
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    typingword = Random.Range(0, this.array.Length);
                    ++start;
                    this.kana.GetComponent<Text>().text = "";
                    if (Endless2 == false)
                    {
                        sw.Reset();
                        sw.Start();
                    }
                }
            }

        }
        else if (start == 1)
        {
            if (bgm == true)
            {
                audioSource2.PlayOneShot(sound7, (SoundAmounts2 / 10) * 2);
                bgm = false;
            }

            if (Endless2 == false)
            {
                ts = sw.Elapsed;
                int times = 60 - ts.Seconds;
                this.time.GetComponent<Text>().text = times.ToString();
            }

            this.jp.GetComponent<Text>().text = array[typingword].Japanease;
            if (yomikata2 == true)
            {
                this.yomi.GetComponent<Text>().text = array[typingword].Kana;
            }

            if (array[typingword].Kana.Length == typingindex)
            {
                Log.Add(array[typingword]);
                while (true)
                {
                    typingword = Random.Range(0, this.array.Length);
                    if (!Log.Contains(array[typingword]))
                    {
                        break;
                    }
                }
                typingindex = 0;
                this.kana.GetComponent<Text>().text = "";
                this.ball.copySuccess();
                this.ball.TextuersReset();
                audioSource.PlayOneShot(sound3 , SoundAmounts2);
                //f = array[a].Kana.Length / 2;
            }

            if (SmartPhoneMode2 == false && SmartPhoneModeRome2 == false)
            {

                if (Input.anyKeyDown)
                {
                    string henn = array[typingword].Kana[typingindex].ToString();
                    string keyStr = Input.inputString;
                    bool end;

                    if (array[typingword].Kana.Length - 1 != typingindex)
                    {
                        char ya = array[typingword].Kana[typingindex + 1];
                        if (ya == 'ゃ' || ya == 'ゅ' || ya == 'ょ')
                        {
                            henn += ya;
                        }
                        if (henn == "ふ")
                        {
                            if (ya == 'ぁ' || ya == 'ぃ' || ya == 'ぇ' || ya == 'ぉ')
                            {
                                henn += ya;
                            }
                        }
                    }

                    if (array[typingword].Kana.Length - 1 != typingindex)
                    {
                        if (henn == "っ")
                        {
                            henn = array[typingword].Kana[typingindex + 1].ToString();
                            ltu = true;
                            if (array[typingword].Kana.Length - 2 != typingindex)
                            {
                                char ya = array[typingword].Kana[typingindex + 2];
                                if (ya == 'ゃ' || ya == 'ゅ' || ya == 'ょ')
                                {
                                    henn += ya;
                                }
                                if (henn == "ふ")
                                {
                                    if (ya == 'ぁ' || ya == 'ぃ' || ya == 'ぇ' || ya == 'ぉ')
                                    {
                                        henn += ya;
                                    }
                                }
                            }
                        }
                    }

                    bool h = hanntei(henn, keyStr, i, out end);
                    if (h)
                    {
                        ++i;
                        ++succes;
                        this.kana.GetComponent<Text>().text += keyStr;
                        //sounds[0].Play();
                        audioSource.PlayOneShot(sound1 , SoundAmounts2);
                        score += 10;
                    }
                    else
                    {
                        ++miss;
                        audioSource.PlayOneShot(sound2, (SoundAmounts2/10)*7);
                        if (score > 0)
                        {
                            score -= 5;
                        }
                    }

                    if (end == true)
                    {
                        //Debug.Log(f);
                        //if (b == f)
                        //{
                        //    this.ball.TexturesChange();
                        //}
                        ++typingindex;
                        i = 0;
                    }
                }
            }

            if (SmartPhoneMode2 == true)
            {
                string henn2 = array[typingword].Kana[typingindex].ToString();
                string text = inputField.text;
                this.inputField.Select();
                    if (inputField.text != "")
                    {
                    
                    if (text[text.Length-1].ToString() == henn2)
                    {
                        typingindex++;
                        ++succes;
                        score += 20;
                        audioSource.PlayOneShot(sound1 , SoundAmounts2);
                        this.kana.GetComponent<Text>().text += text[text.Length-1];
                        this.inputField.text = "";
                    }
                    else
                    {
                        bool h2 = hanntei2(henn2, text[text.Length-1].ToString());
                        if (h2)
                        {
                        }
                        else 
                        {
                            ++miss;
                            audioSource.PlayOneShot(sound2 , (SoundAmounts2 / 10) * 7);
                            if (score > 0)
                            {
                                score -= 10;
                            }
                            this.inputField.text = "";
                        }
                    }
                }
            }

            if (SmartPhoneModeRome2 == true)
            {
                string henn = array[typingword].Kana[typingindex].ToString();
                string text = inputField.text;
                bool end;
                if (inputField.text!= "")
                {
                    if (array[typingword].Kana.Length - 1 != typingindex)
                    {
                        char ya = array[typingword].Kana[typingindex + 1];
                        if (ya == 'ゃ' || ya == 'ゅ' || ya == 'ょ')
                        {
                            henn += ya;
                        }
                        if (henn == "ふ")
                        {
                            if (ya == 'ぁ' || ya == 'ぃ' || ya == 'ぇ' || ya == 'ぉ')
                            {
                                henn += ya;
                            }
                        }
                    }

                    if (array[typingword].Kana.Length - 1 != typingindex)
                    {
                        if (henn == "っ")
                        {
                            henn = array[typingword].Kana[typingindex + 1].ToString();
                            ltu = true;
                            if (array[typingword].Kana.Length - 2 != typingindex)
                            {
                                char ya = array[typingword].Kana[typingindex + 2];
                                if (ya == 'ゃ' || ya == 'ゅ' || ya == 'ょ')
                                {
                                    henn += ya;
                                }
                                if (henn == "ふ")
                                {
                                    if (ya == 'ぁ' || ya == 'ぃ' || ya == 'ぇ' || ya == 'ぉ')
                                    {
                                        henn += ya;
                                    }
                                }
                            }
                        }
                    }

                    bool h = hanntei(henn, text[text.Length-1].ToString(), i, out end);
                    if (h)
                    {
                        ++i;
                        ++succes;
                        this.kana.GetComponent<Text>().text += text[text.Length-1].ToString();
                        audioSource.PlayOneShot(sound1 , SoundAmounts2);
                        score += 10;
                        this.inputField.text = "";
                    }
                    else
                    {
                        ++miss;
                        audioSource.PlayOneShot(sound2, (SoundAmounts2 / 10) * 7);
                        if (score > 0)
                        {
                            score -= 5;
                            this.inputField.text = "";
                        }
                    }

                    if (end == true)
                    {
                        ++typingindex;
                        i = 0;
                    }
                }
            }

            if (Endless2 == false)
            {
                if (ts.Minutes >= 1)
                {
                    audioSource2.Stop();
                    audioSource.PlayOneShot(sound5, SoundAmounts2);
                    sw.Stop();
                    start = 4;
                    ball.Destory();
                    this.jp.GetComponent<Text>().text = "GAME CLEAR";
                    this.jp.GetComponent<Text>().color = new Color(255f, 255f, 0f, 255f);
                    this.jp.GetComponent<Outline>().effectColor = new Color(255f, 255f, 0f, 255f);
                    this.kana.GetComponent<Text>().text = "スコア: " + score;
                    restart.SetActive(true);
                    this.misstype.GetComponent<Text>().text = "ミスタイプ\n" + miss.ToString() + "回";
                    this.succestype.GetComponent<Text>().text = "成功タイプ\n" + succes.ToString() + "回";
                    double succesrateI = (succes / (succes + miss)) * 100;
                    this.succesrate.GetComponent<Text>().text = "成功確率\n" + succesrateI.ToString("0.0") + "%";
                    this.inputField.text = "";
                    fieldObject.SetActive(false);
                    SendScore.OnSendScore();
                }

            }


            if (Input.GetKeyDown(KeyCode.Escape))
            {
                start = 0;
                SceneManager.LoadScene("TitleScene");
            }
        }

        this.scoreboard.GetComponent<Text>().text = "スコア:"+score.ToString();

        this.img.color = Color.Lerp(this.img.color, Color.clear, Time.deltaTime);

        SmartPhoneMode2 = Toggle.GetMode();
    }


    //private void SavesScore()
    //{
    //    data.ScoreRankingArray.Add(score);
    //    var serializer = new XmlSerializer(typeof(XmlData));
    //    //var xmlText = Resources.Load<TextAsset>("test.xml").text;
    //    string fileName = "test2.xml";
    //    using (var sw = new StreamWriter(fileName))
    //    {
    //        serializer.Serialize(sw, this.data);
    //    }
    //}

    //static XmlData ScoreLoad()
    //{
    //    var serializer = new XmlSerializer(typeof(XmlData));
    //    //var xmlText = Resources.Load<TextAsset>("test.xml").text;
    //    string fileName = "test2.xml";
    //    XmlData data;
    //    using (var sr = new StreamReader(fileName))
    //    {
    //        data = (XmlData)serializer.Deserialize(sr);
    //    }

    //    data.ScoreRankingArray.Sort();
    //    Debug.Log(data.ScoreRankingArray[data.ScoreRankingArray.Count-1]);
    //    return data;
    //}



    public void tekiitemF()
    {

        if (lifePoint > 0)
        {
            lifeArray[lifePoint - 1].SetActive(false);
            lifePoint--;
            Log.Add(array[typingword]);
            while (true)
            {
                typingword = Random.Range(0, this.array.Length);
                if (!Log.Contains(array[typingword]))
                {
                    break;
                }
            }
            typingindex = 0;
            i = 0;
            this.kana.GetComponent<Text>().text = "";
            this.ball.copyFailure();
            this.ball.TextuersReset();
            audioSource.PlayOneShot(sound4, (SoundAmounts2 / 10) * 3);
            this.img.color = new Color(0.5f, 0f, 0f, 0.5f);
            //f = array[typingword].Kana.Length / 2;
        }
        if (lifePoint <= 0)
        {
            audioSource2.Stop();
            audioSource.PlayOneShot(sound6 , SoundAmounts2);
            this.jp.GetComponent<Text>().text = "GAME OVER";
            this.jp.GetComponent<Text>().color = new Color(255f, 0f, 0f, 255f);
            this.jp.GetComponent<Outline>().effectColor = new Color(255f, 0f, 0f, 255f);
            this.kana.GetComponent<Text>().text = "スコア:" + score;
            start = 3;
            typingword = 0;
            typingindex = 0;
            i = 0;
            this.ball.Destory();
            this.misstype.GetComponent<Text>().text = "ミスタイプ\n" + miss.ToString() + "回";
            this.succestype.GetComponent<Text>().text = "成功タイプ\n" + succes.ToString() + "回";
            double succesrateI = (succes / (succes + miss)) * 100;
            this.succesrate.GetComponent<Text>().text = "成功確率\n" + succesrateI.ToString("0.0") + "%";
            this.inputField.text = "";
            fieldObject.SetActive(false);
            restart.SetActive(true);
        }
    }


    bool hanntei2(string kana2, string input)
    {
        switch (kana2)
        {
            case "が":
                if(input == "か")
                {
                    return true;
                }
                break;

            case "ぎ":
                if (input == "き")
                {
                    return true;
                }
                break;

            case "ぐ":
                if (input == "く")
                {
                    return true;
                }
                break;

            case "げ":
                if (input == "け")
                {
                    return true;
                }
                break;

            case "ご":
                if (input == "こ")
                {
                    return true;
                }
                break;

            case "ざ":
                if (input == "さ")
                {
                    return true;
                }
                break;

            case "じ":
                if (input == "し")
                {
                    return true;
                }
                break;

            case "ず":
                if (input == "す")
                {
                    return true;
                }
                break;

            case "ぜ":
                if (input == "せ")
                {
                    return true;
                }
                break;

            case "ぞ":
                if (input == "そ")
                {
                    return true;
                }
                break;

            case "だ":
                if (input == "た")
                {
                    return true;
                }
                break;

            case "ぢ":
                if (input == "ち")
                {
                    return true;
                }
                break;

            case "づ":
                if (input == "つ")
                {
                    return true;
                }
                break;

            case "で":
                if (input == "て")
                {
                    return true;
                }
                break;

            case "ど":
                if (input == "と")
                {
                    return true;
                }
                break;

            case "ば":
                if (input == "は")
                {
                    return true;
                }
                break;

            case "び":
                if (input == "ひ")
                {
                    return true;
                }
                break;

            case "ぶ":
                if (input == "ふ")
                {
                    return true;
                }
                break;

            case "べ":
                if (input == "へ")
                {
                    return true;
                }
                break;

            case "ぼ":
                if (input == "ほ")
                {
                    return true;
                }
                break;

            case "ぱ":
                if (input == "は")
                {
                    return true;
                }
                else if (input == "ば")
                {
                    return true;
                }
                break;

            case "ぴ":
                if (input == "ひ")
                {
                    return true;
                }
                else if (input == "び")
                {
                    return true;
                }
                break;

            case "ぷ":
                if (input == "ふ")
                {
                    return true;
                }
                else if (input == "ぶ")
                {
                    return true;
                }
                break;

            case "ぺ":
                if (input == "へ")
                {
                    return true;
                }
                else if (input == "べ")
                {
                    return true;
                }
                break;

            case "ぽ":
                if (input == "ほ")
                {
                    return true;
                }
                else if (input == "ぼ")
                {
                    return true;
                }
                break;

            case "っ":
                if (input == "つ")
                {
                    return true;
                }
                break;

            case "ゃ":
                if (input == "や")
                {
                    return true;
                }
                break;

            case "ゅ":
                if (input == "ゆ")
                {
                    return true;
                }
                break;

            case "ょ":
                if (input == "よ")
                {
                    return true;
                }
                break;

            case "ぁ":
                if (input == "あ")
                {
                    return true;
                }
                break;

            case "ぃ":
                if (input == "い")
                {
                    return true;
                }
                break;

            case "ぅ":
                if (input == "う")
                {
                    return true;
                }
                break;

            case "ぇ":
                if (input == "え")
                {
                    return true;
                }
                break;

            case "ぉ":
                if (input == "ぉ")
                {
                    return true;
                }
                break;
        }

        return false;
    }




    bool hanntei(string kana, string key, int index, out bool end)
    {
        end = false;
        switch (kana)
        {
            case "あ":
                if (index == 0 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "い":
                if (index == 0 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "う":
                if (index == 0 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "え":
                if (index == 0 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "お":
                if (index == 0 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "か":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "き":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "く":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "け":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "こ":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "さ":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "し":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {
                    if (key == "i")
                    {
                        end = true;
                        return true;
                    }
                    else if (key == "h")
                    {
                        return true;
                    }
                }
                else if (index == 2 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "す":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "せ":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;
                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "そ":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "た":
                if (index == 0 && key == "t")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ち":
                if (index == 0)
                {
                    if (key == "t")
                    {

                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (key == "c")
                    {
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            aa = 2;
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (aa == 1 && key == "i")
                    {
                        end = true;
                        return true;
                    }
                    else if (aa == 2 && key == "h")
                    {
                        return true;
                    }
                }
                else if (index == 2 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "つ":
                if (index == 0 && key == "t")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {
                    if (key == "u")
                    {
                        end = true;
                        return true;
                    }
                    else if (key == "s")
                    {
                        return true;
                    }
                }
                else if (index == 2 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "て":
                if (index == 0 && key == "t")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "と":
                if (index == 0 && key == "t")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "な":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "に":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぬ":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "ね":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "の":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "は":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ひ":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ふ":
                if (index == 0)
                {
                    if (key == "f" || key == "h")
                    {
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "へ":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ほ":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "ま":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "み":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "む":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "め":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "も":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "や":
                if (index == 0 && key == "y")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ゆ":
                if (index == 0 && key == "y")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "よ":
                if (index == 0 && key == "y")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "ら":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "り":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "る":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "れ":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ろ":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "わ":
                if (index == 0 && key == "w")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "を":
                if (index == 0 && key == "w")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "ん":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "n")
                {
                    end = true;
                    return true;
                }
                break;

            case "しゃ":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "h" || key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "しゅ":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "h" || key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "しょ":
                if (index == 0 && key == "s")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "h" || key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ちゃ":
                if (index == 0)
                {
                    if (key == "t")
                    {
                        aa = 1;
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    if (key == "c")
                    {
                        aa = 2;
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (aa == 1)
                    {
                        if (key == "y")
                        {
                            aa = 1;
                            return true;
                        }
                        if (key == "i")
                        {
                            aa = 2;
                            return true;
                        }
                    }
                    if (aa == 2)
                    {
                        if (key == "h")
                        {
                            aa = 3;
                            return true;
                        }
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "l" || key == "x")
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (aa == 3)
                    {
                        if (key == "i")
                        {
                            aa = 2;
                            return true;
                        }
                        else if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (aa == 1)
                    {
                        if (key == "y")
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "l" || key == "x")
                        {
                            aa = 2;
                            return true;
                        }
                    }
                }
                else if (index == 4)
                {
                    if (aa == 1)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "y")
                        {
                            return true;
                        }
                    }
                }
                else if (index == 5)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ちゅ":
                if (index == 0)
                {
                    if (key == "t")
                    {
                        aa = 1;
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    if (key == "c")
                    {
                        aa = 2;
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (aa == 1)
                    {
                        if (key == "y")
                        {
                            aa = 1;
                            return true;
                        }
                        if (key == "i")
                        {
                            aa = 2;
                            return true;
                        }
                    }
                    if (aa == 2)
                    {
                        if (key == "h")
                        {
                            aa = 3;
                            return true;
                        }
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "l" || key == "x")
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (aa == 3)
                    {
                        if (key == "i")
                        {
                            aa = 2;
                            return true;
                        }
                        else if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (aa == 1)
                    {
                        if (key == "y")
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "l" || key == "x")
                        {
                            aa = 2;
                            return true;
                        }
                    }
                }
                else if (index == 4)
                {
                    if (aa == 1)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "y")
                        {
                            return true;
                        }
                    }
                }
                else if (index == 5)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ちょ":
                if (index == 0)
                {
                    if (key == "t")
                    {
                        aa = 1;
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    if (key == "c")
                    {
                        aa = 2;
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (aa == 1)
                    {
                        if (key == "y")
                        {
                            aa = 1;
                            return true;
                        }
                        if (key == "i")
                        {
                            aa = 2;
                            return true;
                        }
                    }
                    if (aa == 2)
                    {
                        if (key == "h")
                        {
                            aa = 3;
                            return true;
                        }
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "l" || key == "x")
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (aa == 3)
                    {
                        if (key == "i")
                        {
                            aa = 2;
                            return true;
                        }
                        else if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (aa == 1)
                    {
                        if (key == "y")
                        {
                            aa = 1;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "l" || key == "x")
                        {
                            aa = 2;
                            return true;
                        }
                    }
                }
                else if (index == 4)
                {
                    if (aa == 1)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "y")
                        {
                            return true;
                        }
                    }
                }
                else if (index == 5)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ふぁ":
                if (index == 0 && key == "f")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "u")
                    {
                        return true;
                    }
                    else if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (key == "l")
                    {
                        return true;
                    }
                }
                else if (index == 3)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ふぃ":
                if (index == 0 && key == "f")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "u")
                    {
                        return true;
                    }
                    else if (key == "i")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (key == "l")
                    {
                        return true;
                    }
                }
                else if (index == 3)
                {
                    if (key == "i")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ふぇ":
                if (index == 0 && key == "f")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "u")
                    {
                        return true;
                    }
                    else if (key == "e")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (key == "l")
                    {
                        return true;
                    }
                }
                else if (index == 3)
                {
                    if (key == "e")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ふぉ":
                if (index == 0 && key == "f")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "u")
                    {
                        return true;
                    }
                    else if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (key == "l")
                    {
                        return true;
                    }
                }
                else if (index == 3)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ー":
                if (index == 0 && key == "-")
                {
                    end = true;
                    return true;
                }
                break;

            case "ば":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "び":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぶ":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "べ":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぼ":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぱ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぴ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぷ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぺ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぽ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "が":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぎ":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぐ":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "げ":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ご":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "ざ":
                if (index == 0 && key == "z")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "じ":
                if (index == 0)
                {
                    if (key == "j" || key == "z")
                    {
                        if (ltu)
                        {
                            ltu = false;

                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ず":
                if (index == 0 && key == "z")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぜ":
                if (index == 0 && key == "z")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぞ":
                if (index == 0 && key == "z")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "だ":
                if (index == 0 && key == "d")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぢ":
                if (index == 0 && key == "d")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "づ":
                if (index == 0 && key == "d")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "で":
                if (index == 0 && key == "d")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ど":
                if (index == 0 && key == "d")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぁ":
                if (index == 0)
                {
                    if (key == "l" || key == "x")
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "a")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぃ":
                if (index == 0)
                {
                    if (key == "l" || key == "x")
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "i")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぅ":
                if (index == 0)
                {
                    if (key == "l" || key == "x")
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "u")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぇ":
                if (index == 0)
                {
                    if (key == "l" || key == "x")
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "e")
                {
                    end = true;
                    return true;
                }
                break;

            case "ぉ":
                if (index == 0)
                {
                    if (key == "l" || key == "x")
                    {
                        return true;
                    }
                }
                else if (index == 1 && key == "o")
                {
                    end = true;
                    return true;
                }
                break;

            case "きゃ":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "きゅ":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "きょ":
                if (index == 0 && key == "k")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ぎゃ":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ぎゅ":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ぎょ":
                if (index == 0 && key == "g")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "じゃ":
                if (index == 0)
                {
                    if (key == "j")
                    {
                        aa = 1;
                        if (ltu)
                        {
                            ltu = false;
                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    if (key == "z")
                    {
                        aa = 2;
                        if (ltu)
                        {
                            ltu = false;
                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (key == "a")
                    {
                        if (aa == 1)
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                    else if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "じゅ":
                if (index == 0)
                {
                    if (key == "j")
                    {
                        aa = 1;
                        if (ltu)
                        {
                            ltu = false;
                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    if (key == "z")
                    {
                        aa = 2;
                        if (ltu)
                        {
                            ltu = false;
                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (key == "u")
                    {
                        if (aa == 1)
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                    else if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "じょ":
                if (index == 0)
                {
                    if (key == "j")
                    {
                        aa = 1;
                        if (ltu)
                        {
                            ltu = false;
                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                    if (key == "z")
                    {
                        aa = 2;
                        if (ltu)
                        {
                            ltu = false;
                            end = true;
                            return true;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else if (index == 1)
                {
                    if (key == "o")
                    {
                        if (aa == 1)
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                    else if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "にゃ":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "にゅ":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "にょ":
                if (index == 0 && key == "n")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ひゃ":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ひゅ":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ひょ":
                if (index == 0 && key == "h")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "びゃ":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "びゅ":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "びょ":
                if (index == 0 && key == "b")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ぴゃ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ぴゅ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "ぴょ":
                if (index == 0 && key == "p")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "みゃ":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "みゅ":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "みょ":
                if (index == 0 && key == "m")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "りゃ":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "a")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "a")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "りゅ":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "u")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "u")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;

            case "りょ":
                if (index == 0 && key == "r")
                {
                    if (ltu)
                    {
                        ltu = false;

                        end = true;
                        return true;
                    }
                    else
                    {
                        return true;
                    }
                }
                else if (index == 1)
                {

                    if (key == "i")
                    {
                        aa = 1;
                        return true;
                    }
                    else if (key == "y")
                    {
                        aa = 2;
                        return true;
                    }
                }
                else if (index == 2)
                {
                    if (aa == 1)
                    {
                        if (key == "l" || key == "x")
                        {
                            return true;
                        }
                    }
                    else if (aa == 2)
                    {
                        if (key == "o")
                        {
                            ++typingindex;
                            end = true;
                            return true;
                        }
                    }
                }
                else if (index == 3)
                {
                    if (key == "y")
                    {
                        return true;
                    }
                }
                else if (index == 4)
                {
                    if (key == "o")
                    {
                        ++typingindex;
                        end = true;
                        return true;
                    }
                }
                break;
        }
        return false;
    }
}

