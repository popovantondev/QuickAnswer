// Quick Answer S04 static and source-integrity release validation (no network/API calls).
import fs from 'node:fs';
import path from 'node:path';
import {spawnSync} from 'node:child_process';
const root=path.resolve(import.meta.dirname,'..'),ext=path.join(root,'edge-quick-answer');
let count=0;
function check(ok,message){if(!ok)throw new Error(`FAIL ${message}`);++count;console.log('PASS',message);}
const text=(p)=>fs.readFileSync(p,'utf8');
const present=(p)=>fs.existsSync(p)&&fs.statSync(p).isFile();
const manifest=JSON.parse(text(path.join(ext,'manifest.json')));
check(manifest.manifest_version===3,'valid Manifest V3');
check(manifest.version==='1.8.4','extension version 1.8.4');
check(manifest.action?.default_popup==='popup.html','popup entry unchanged');
const expected=['qa-dom-153','qa-shot-153','qa-mode-153','qa-region-153'];
const mapped=['Ctrl+Shift+1','Ctrl+Shift+2','Ctrl+Shift+3','Ctrl+Shift+4'];
const assigned=Object.entries(manifest.commands||{}).filter(([k,v])=>v.suggested_key);
check(assigned.length===4,'Edge allowed maximum of 4 suggested shortcuts');
for(let i=0;i<4;i++)check(manifest.commands[expected[i]]?.suggested_key?.windows===mapped[i],`preserved shortcut ${expected[i]}`);
check(manifest.host_permissions?.includes('https://api.groq.com/*'),'Groq backend unchanged');
check(manifest.host_permissions?.includes('https://generativelanguage.googleapis.com/*'),'Gemini backend unchanged');
check(manifest.host_permissions?.includes('http://127.0.0.1:8765/*'),'local ChatGPT/Haiku bridge only on loopback');
for(const sz of [16,32,48,128])check(fs.statSync(path.join(ext,`icons/icon${sz}.png`)).size>200,`icon ${sz}px`);
check(text(path.join(ext,'icons/quickanswer.svg')).match(/#ff8a1f|#ff861c|#ffac36/i),'orange source icon');
const ids={
 popup:['provider','mode','reasoning','fastMode','status','stats','settingsTop','settings','dom','shot','region','desktop','retry','shortcuts'],
 settings:['language','theme','provider','mode','reasoning','fastMode','status','apiKey','apiKey2','apiKey3','groqKey','groqKey2','groqKey3','lunaToken','quality','qualityLabel','rememberType','cacheEnabled','diagnostics','reqCount','lastTime','usageDetail','quotaRemaining','quotaWarning','model','debug','resetSite','shortcuts','backupPassword','backupConfirm','export','import','importFile','backupResult']
};
for(const [name,required] of Object.entries(ids)){
 const html=text(path.join(ext,`${name}.html`));
 for(const id of required)check(new RegExp(`\\bid="${id}"`).test(html),`${name} working control: ${id}`);
 check(html.includes('popup.css')||html.includes('settings.css'),`${name} stylesheet`);
}
for(const page of ['popup','settings','capture','debug']){
 const html=text(path.join(ext,`${page}.html`));
 for(const href of [...html.matchAll(/(?:href|src)="([^"#]+)"/g)].map(m=>m[1])){
  if(!href.includes(':')&&!href.startsWith('data:'))check(present(path.join(ext,href)),`local asset ${page}: ${href}`);
 }
}
const loc=text(path.join(ext,'i18n.js')); const match=loc.match(/const catalogs=(\{[\s\S]*?\});\r?\n/);
check(Boolean(match),'runtime i18n catalog parse');
const translations=JSON.parse(match[1]);
const langs=['ru','de','en']; const sourceKeys=Object.keys(translations.ru).sort();
for(const lang of langs){
 check(JSON.stringify(Object.keys(translations[lang]||{}).sort())===JSON.stringify(sourceKeys),`${lang} language-key parity`);
 check(sourceKeys.every(k=>typeof translations[lang][k]==='string'&&translations[lang][k].trim().length>0),`${lang} nonempty translations`);
 for(const p of [`docs/index-${lang}.html`,`docs/Guide-${lang}.html`,`docs/assets/screenshots/popup-${lang}.png`])check(present(path.join(root,p)),`${lang}: ${p}`);
 const homeLabel={ru:'← На страницу программы',de:'← Zur Programmseite',en:'← Program page'}[lang],landing=lang==='de'?'index.html':`index-${lang}.html`;
 check(new RegExp(`<a\\b[^>]*href="${landing}"[^>]*>\\s*${homeLabel}\\s*</a>`).test(text(path.join(root,`docs/Guide-${lang}.html`))),`${lang}: guide button to the program page`);
}
for(const file of ['docs/index.html','docs/assets/site.css','docs/assets/app-icon.png','docs/assets/kit/kit.css','docs/assets/kit/kit.js','CHANGELOG.md','README.md','README.en.md','README.ru.md','docs/RELEASE.md','docs/VERIFICATION.md','docs/RIGHTS.md','docs/RIGHTS.de.md','docs/RIGHTS.ru.md'])check(present(path.join(root,file)),`project asset ${file}`);
check(text(path.join(ext,'popup.css')).includes('--accent: #ff8a1f'),'popup orange design token');
check(text(path.join(ext,'settings.css')).includes('--orange:#ff8a1f'),'settings orange design token');
check(text(path.join(root,'docs/assets/site.css')).includes('--accent:#ff8a1f'),'site orange design token');
for(const file of [...fs.readdirSync(ext).filter(x=>x.endsWith('.js')).map(x=>path.join(ext,x)),path.join(ext,'companion/luna-bridge.js')]){
 const run=spawnSync('node',['--check',file],{encoding:'utf8'});
 check(run.status===0,`JS syntax ${path.relative(root,file)}`);
}
const secretFiles=fs.readdirSync(ext).filter(x=>/\.(js|html|json|css)$/.test(x)).map(x=>path.join(ext,x));
secretFiles.push(path.join(ext,'companion/luna-bridge.js'));
for(const file of secretFiles){const s=text(file);check(!/gsk_[a-zA-Z0-9]{25,}|AIza[a-zA-Z0-9_-]{30,}/.test(s),`no embedded provider keys: ${path.basename(file)}`);}
check(!manifest.permissions.includes('debugger'),'no added debugger permission');
// 1.8.3: added strings (Haiku, fast mode, browser-neutral texts) exist in all three languages.
const extraBlock=loc.match(/const extra=\{([\s\S]*?)\n \};/);
check(Boolean(extraBlock),'1.8.3 extra strings block');
const extraKeys=l=>[...(extraBlock[1].match(new RegExp(`\\n  ${l}:\\{([\\s\\S]*?)\\}(?:,\\n|$)`))?.[1]||'').matchAll(/(\w+):'/g)].map(m=>m[1]).sort().join(',');
check(extraKeys('ru').length>0&&extraKeys('ru')===extraKeys('de')&&extraKeys('ru')===extraKeys('en'),'1.8.3 strings: RU/DE/EN key parity');
for(const name of ['popup','settings']){const html=text(path.join(ext,`${name}.html`));check(/value="haiku"/.test(html),`${name}: Claude Haiku selectable`);check(!/1\.7\.\d/.test(html.replace(/<!--[\s\S]*?-->/g,'')),`${name}: no hard-coded old version`);}
check(!/edge:\/\/extensions\/shortcuts/.test(text(path.join(ext,'popup.js'))+text(path.join(ext,'settings.js'))),'shortcut page follows the browser (Edge or Chrome)');
for(const f of ['START_LUNA.cmd','START_LUNA_HIDDEN.vbs'])check(!/(?<![A-Za-z])[A-Z]:\\/i.test(text(path.join(ext,'companion',f))),`companion/${f}: no machine-specific path`);
console.log(`ALL PASSED: ${count} source/static checks. Edge/Windows live testing still required.`);
