<h1>Santa Town: A Phone-Connected Mixed Reality Prototype</h1>
<p>This project explores how a device outside a headset can shape what happens inside it. Someone uses a web page on their phone to hide a message in one of three gift boxes. The headset wearer finds it in a Christmas town placed in their own room.</p>
<h2>Background</h2>
<p>The idea came from a classroom session in which 20 learners used VR to learn about the human brain. Managing that many headsets while leaving learners free to explore was difficult. This prototype is a first step towards giving teachers some control from an external device without removing learner agency.</p>
<h2>How it works</h2>
<ol>
<li>The sender opens the web link, chooses the red, yellow or green box, and writes a message.</li>
<li>The message is saved to a Firebase Realtime Database.</li>
<li>The headset app checks the database every two seconds.</li>
<li>The player presses Begin and selects a box.</li>
<li>The correct box opens and shows the message. Otherwise, the player is asked to try again.</li>
</ol>
<p>The phone and headset do not need to be paired or on the same network. Both need internet access and use the same room code.</p>
<h2>Built with</h2>
<ul>
<li>Unity 6.3 LTS (6000.3.19f1), Mixed Reality template</li>
<li>XR Interaction Toolkit, AR Foundation, XR Hands and OpenXR</li>
<li>Meta Quest</li>
<li>Firebase Realtime Database</li>
<li>GitHub Pages for the phone page</li>
</ul>
<h2>Project structure</h2>
<table>
<tr><th>Script or object</th><th>Purpose</th></tr>
<tr><td><code>GiftWishOnline.cs</code></td><td>Fetches the message and checks the player's choice</td></tr>
<tr><td><code>GiftsOnFloor.cs</code></td><td>Turns on passthrough and places the town and gifts</td></tr>
<tr><td><code>PalmPanel.cs</code></td><td>Keeps the panels beside the left hand or controller</td></tr>
<tr><td><code>GiftWishServer.cs</code></td><td>Earlier local network version, kept disabled</td></tr>
<tr><td><code>GiftManager</code></td><td>Scene object that runs the gift and message logic</td></tr>
<tr><td><code>IntroCanvas</code></td><td>Welcome text and Begin button</td></tr>
<tr><td><code>WishCanvas</code></td><td>Hints and the hidden message</td></tr>
<tr><td><code>Town</code></td><td>Houses, trees, snow and characters</td></tr>
</table>
<p>The phone page (<code>index.html</code>) is kept in the separate <code>GiftWishOnline</code> repository.</p>
<h2>Setup</h2>
<ol>
<li>Create a Firebase Realtime Database with rules that limit access to room codes of at least eight characters.</li>
<li>Add the database address to <code>index.html</code> and publish the page with GitHub Pages.</li>
<li>In Unity, enter the database address and room code on <code>GiftManager</code>.</li>
<li>Run Space Setup on the headset.</li>
<li>Switch the build platform to Meta Quest or Android, set Internet Access to Require, then build and run.</li>
<li>Share the link: <code>https://&lt;username&gt;.github.io/&lt;repository&gt;/#room=&lt;room-code&gt;</code></li>
</ol>
<h2>Limitations</h2>
<p>This is a prototype and not a secure messaging service. Anyone with the database address and room code can read or replace a message, so it should not be used for personal or learner information. Teacher controls have not yet been built.</p>
<h2>Next steps</h2>
<ul>
<li>A teacher dashboard for guiding several headsets</li>
<li>Learner choices that the teacher can unlock</li>
<li>Message approval before anything appears in the headset</li>
<li>Applying the approach to lesson content, such as the human brain</li>
</ul>
<h2>Credits</h2>
<p>Models and animations were sourced from <a href="https://sketchfab.com">Sketchfab</a> and <a href="https://www.mixamo.com">Mixamo</a>, and belong to their creators.</p>
<h2>Demo</h2>
<p><a href="PASTE-YOUR-VIDEO-LINK-HERE">Watch the demo video</a></p>
