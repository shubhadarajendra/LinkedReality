<h1>🎄 Santa Town: The Mystery Wish</h1>
<blockquote>
<p>Three presents. One secret message. Can you find it?</p>
</blockquote>
<p>A mixed reality prototype where someone <strong>outside the headset</strong> hides a message from their phone, and the player <strong>inside</strong> discovers it in a Christmas town on their own floor.</p>
<p>Behind the festive fun is a classroom question: <strong>how well can an external device shape a headset experience?</strong></p>
<h2>🎮 How to play</h2>
<table>
<thead>
<tr>
<th>Step</th>
<th>📱 The wish sender</th>
<th>🥽 The player</th>
</tr>
</thead>
<tbody>
<tr>
<td>1</td>
<td>Opens the web link</td>
<td>Reads the welcome panel on their left hand</td>
</tr>
<tr>
<td>2</td>
<td>Picks the red, yellow or green box</td>
<td>Presses <strong>Begin</strong></td>
</tr>
<tr>
<td>3</td>
<td>Writes a message and saves it</td>
<td>Watches the town and presents appear</td>
</tr>
<tr>
<td>4</td>
<td>Waits for the reaction</td>
<td>Selects a box</td>
</tr>
<tr>
<td>5</td>
<td></td>
<td>Wrong box: try again. Right box: it opens and reveals the message ✨</td>
</tr>
</tbody>
</table>
<h2>🧩 How it works</h2>
<p align="center"><b>📱 Phone web page</b> → <b>Firebase database</b> → <b>🥽 Unity app on Quest</b> → <b>🎁 Gifts and palm panel</b></p>
<p>The phone and headset never pair. They only need internet access and the same <strong>room code</strong>.</p>
<h2>🛠️ Built with</h2>
<ul>
<li>Unity 6.3 LTS (6000.3.19f1), Mixed Reality template</li>
<li>XR Interaction Toolkit, AR Foundation, XR Hands, OpenXR</li>
<li>Meta Quest</li>
<li>Firebase Realtime Database</li>
<li>GitHub Pages for the phone page</li>
</ul>
<h2>🗺️ Project structure</h2>
<pre><code class="language-text">Assets/
├── Scenes/SampleScene       Main scene
├── Scripts/
│   ├── GiftWishOnline.cs    Fetches the wish, checks guesses, shows the message
│   ├── GiftsOnFloor.cs      Turns on passthrough, places town and presents
│   ├── PalmPanel.cs         Keeps a panel by the left hand or controller
│   └── GiftWishServer.cs    Backup: local Wi-Fi version (keep disabled)
└── new year/                Models, animations and audio
</code></pre>
<p>The phone page, <code>index.html</code>, is hosted with GitHub Pages in the <code>GiftWishOnline</code> repository.</p>
<h3>Scene</h3>
<table>
<thead>
<tr>
<th>Object</th>
<th>Role</th>
</tr>
</thead>
<tbody>
<tr>
<td><code>GiftManager</code></td>
<td>Holds <code>GiftsOnFloor</code> and <code>GiftWishOnline</code></td>
</tr>
<tr>
<td><code>Town</code></td>
<td>Houses, trees, snow and characters</td>
</tr>
<tr>
<td><code>animatiom (1)</code>, <code>(2)</code>, <code>(3)</code></td>
<td>The three presents</td>
</tr>
<tr>
<td><code>IntroCanvas</code></td>
<td>Welcome text and Begin button</td>
</tr>
<tr>
<td><code>WishCanvas</code></td>
<td>Hints and the hidden message</td>
</tr>
<tr>
<td><code>MR Interaction Setup</code></td>
<td>Camera, hands, controllers and interaction</td>
</tr>
</tbody>
</table>
<p>Each present has a <code>Box Collider</code>, <code>XR Simple Interactable</code>, <code>XR Poke Filter</code> and <code>Animator</code>.</p>
<p>The template's <code>Goal Manager</code> and <code>Object Spawner</code> are switched off.</p>
<h2>🚀 Setup</h2>
<h3>1. Firebase</h3>
<p>Create a Realtime Database and publish these rules:</p>
<pre><code class="language-json">{&quot;rules&quot;: {&quot;rooms&quot;: {&quot;$room&quot;: {
  &quot;.read&quot;: &quot;$room.length &gt;= 8&quot;,
  &quot;.write&quot;: &quot;$room.length &gt;= 8&quot;,
  &quot;.validate&quot;: &quot;newData.hasChildren(['box','msg','id'])&quot;,
  &quot;box&quot;: {&quot;.validate&quot;: &quot;newData.isNumber() &amp;&amp; newData.val() &gt;= 0 &amp;&amp; newData.val() &lt;= 2&quot;},
  &quot;msg&quot;: {&quot;.validate&quot;: &quot;newData.isString() &amp;&amp; newData.val().length &lt;= 200&quot;},
  &quot;id&quot;: {&quot;.validate&quot;: &quot;newData.isNumber()&quot;},
  &quot;$other&quot;: {&quot;.validate&quot;: false}
}}}}
</code></pre>
<h3>2. Phone page</h3>
<p>Set your database address in the <code>DB</code> line of <code>index.html</code>, then enable GitHub Pages.</p>
<p>Your link is <code>https://&lt;username&gt;.github.io/&lt;repository&gt;/#room=&lt;room-code&gt;</code></p>
<h3>3. Unity</h3>
<p>On <code>GiftManager</code>, fill in:</p>
<ul>
<li><strong>Gift Wish Online:</strong> Boxes (red, yellow, green), Panel Text, Database Url, Room Code</li>
<li><strong>Gifts On Floor:</strong> Gifts, Town, Coaching UI (use <code>IntroCanvas</code>), Features, Plane Manager</li>
</ul>
<h3>4. Headset</h3>
<ol>
<li>Run <strong>Space Setup</strong> on the Quest.</li>
<li>Switch the build platform to <strong>Meta Quest</strong> or <strong>Android</strong>.</li>
<li>Set <strong>Internet Access</strong> to <strong>Require</strong>.</li>
<li><strong>Build And Run</strong>.</li>
</ol>
<h2>⌨️ Editor test keys</h2>
<p>Click the Game view in Play mode.</p>
<table>
<thead>
<tr>
<th>Key</th>
<th>Action</th>
</tr>
</thead>
<tbody>
<tr>
<td><code>B</code></td>
<td>Begin</td>
</tr>
<tr>
<td><code>1</code></td>
<td>Red box</td>
</tr>
<tr>
<td><code>2</code></td>
<td>Yellow box</td>
</tr>
<tr>
<td><code>3</code></td>
<td>Green box</td>
</tr>
</tbody>
</table>
<h2>🔒 Privacy</h2>
<p>This is a prototype, not a secure messaging service. Anyone with the database address and room code can read or replace a message. Do not include personal or learner information, and do not commit your real room code.</p>
<h2>🔭 What's next</h2>
<p>These are ideas, not yet built:</p>
<ul>
<li>Teacher dashboard to guide several headsets</li>
<li>Unlocking learner choices at the right moment</li>
<li>Message approval before it appears</li>
<li>Lesson content, such as exploring the human brain</li>
</ul>
<h2>🙏 Credits</h2>
<p>Models and animations were sourced from <a href="https://sketchfab.com">Sketchfab</a> and <a href="https://www.mixamo.com">Mixamo</a>, and belong to their creators.</p>
<hr />
<p>Made as a final prototype of 2026. More to come in 2027. 🎆</p>
<h2>🎬 Watch the demo</h2>
<p align="center"><a href="PASTE-YOUR-VIDEO-LINK-HERE"><b>▶️ Watch Santa Town in mixed reality</b></a></p>
<h2>🎬 Watch the demo</h2>
<b>▶️ Watch Santa Town in mixed reality</b></a></p>
