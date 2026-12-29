using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GiftWishServer : MonoBehaviour
{
    public XRSimpleInteractable[] boxes;   // 0 = red, 1 = yellow, 2 = green
    public TMP_Text panelText;             // text on your UI panel
    public TMP_Text addressText;           // shows the link to type on the phone
    public string pin = "4821";            // change this, share with your partner

    const string Page = @"<!doctype html><meta charset='utf-8'>
<meta name='viewport' content='width=device-width,initial-scale=1'>
<style>
body{font-family:sans-serif;background:#10102a;color:#fff;padding:16px;text-align:center}
button,textarea,input{width:100%;box-sizing:border-box;font-size:18px;padding:16px;margin:6px 0;border:3px solid transparent;border-radius:12px}
.on{border-color:#fff;font-weight:bold}
</style>
<h2>Hide a New Year wish</h2>
<button style='background:#ff6b6b' onclick='pick(0,this)'>Red box</button>
<button style='background:#ffe066' onclick='pick(1,this)'>Yellow box</button>
<button style='background:#69db7c' onclick='pick(2,this)'>Green box</button>
<textarea id='m' rows='4' maxlength='200' placeholder='Write your wish'></textarea>
<input id='p' inputmode='numeric' placeholder='PIN'>
<button onclick='send()'>Save in the box</button>
<p id='s'></p>
<script>
let box=-1;
try{m.value=localStorage.getItem('wish')||''}catch(e){}
m.oninput=()=>{try{localStorage.setItem('wish',m.value)}catch(e){}};
function pick(i,b){box=i;document.querySelectorAll('button').forEach(x=>x.classList.remove('on'));b.classList.add('on')}
function send(){
 if(box<0||!m.value.trim()){s.textContent='Choose a box and write a wish';return}
 fetch('/send',{method:'POST',body:new URLSearchParams({box,msg:m.value,pin:p.value})})
 .then(r=>r.text()).then(t=>s.textContent=t)
 .catch(()=>s.textContent='Cannot reach headset');
}
</script>";

    readonly ConcurrentQueue<(int box, string msg)> inbox = new ConcurrentQueue<(int, string)>();
    HttpListener listener;
    int winner = -1;
    string wish;

    void Start()
    {
        for (int i = 0; i < boxes.Length; i++)
        {
            int index = i;
            boxes[i].selectEntered.AddListener(_ => Guess(index));
            var anim = boxes[i].GetComponentInChildren<Animator>();
            if (anim) anim.enabled = false;   // wait until opened
        }
        panelText.richText = false;
        panelText.text = "Waiting for your wish...";
        addressText.text = $"http://{LocalIp()}:8080";
        listener = new HttpListener();
        listener.Prefixes.Add("http://*:8080/");
        listener.Start();
        _ = Listen();
    }

    void Update()
    {
        while (inbox.TryDequeue(out var item))
        {
            winner = item.box;
            wish = item.msg;
            foreach (var b in boxes)
            {
                var anim = b.GetComponentInChildren<Animator>();
                if (anim) { anim.Rebind(); anim.Update(0f); anim.enabled = false; }
            }
            panelText.text = "A wish is hidden! Which box is it in?";
        }
    }

    void Guess(int i)
    {
        var anim = boxes[i].GetComponentInChildren<Animator>();
        if (anim)
        {
            anim.enabled = true;
            anim.Play(0, 0, 0f);   // play from the start
        }

        if (winner < 0) panelText.text = "No wish yet. Please wait.";
        else if (i != winner) panelText.text = "Not this one. Try again!";
        else panelText.text = "Happy New Year 2027!\n\n" + wish;
    }

    async Task Listen()
    {
        while (listener.IsListening)
        {
            try
            {
                var ctx = await listener.GetContextAsync();
                string reply = Page, type = "text/html";
                if (ctx.Request.HttpMethod == "POST")
                {
                    using var reader = new StreamReader(ctx.Request.InputStream, Encoding.UTF8);
                    reply = Save(await reader.ReadToEndAsync());
                    type = "text/plain";
                }
                var bytes = Encoding.UTF8.GetBytes(reply);
                ctx.Response.ContentType = type + "; charset=utf-8";
                ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
                ctx.Response.Close();
            }
            catch (System.Exception e) { Debug.Log(e.Message); }
        }
    }

    string Save(string body)
    {
        int box = -1;
        string msg = "", code = "";
        foreach (var pair in body.Split('&'))
        {
            var kv = pair.Split('=');
            if (kv.Length != 2) continue;
            var value = WebUtility.UrlDecode(kv[1]);
            if (kv[0] == "box") int.TryParse(value, out box);
            if (kv[0] == "msg") msg = value.Trim();
            if (kv[0] == "pin") code = value;
        }
        if (code != pin) return "Wrong PIN";
        if (box < 0 || box >= boxes.Length || msg.Length == 0) return "Choose a box and write a wish";
        inbox.Enqueue((box, msg.Length > 200 ? msg.Substring(0, 200) : msg));
        return "Saved! Now let them guess.";
    }

    static string LocalIp()
    {
        try
        {
            using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            s.Connect("8.8.8.8", 65530);
            return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
        }
        catch { return "headset-IP"; }
    }

    void OnDestroy() => listener?.Close();
}