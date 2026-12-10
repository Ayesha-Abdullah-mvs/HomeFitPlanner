const fs = require('fs');
const html = fs.readFileSync('C:/Users/HOME/OneDrive/Desktop/HomeFitPlanner/HomeFitPlanner.Web/wwwroot/index.html', 'utf8');

// Extract locked screen HTML
const subs = html.match(/<section[^>]+id="screen-substitutes-levelup"[^>]*>([\s\S]*?)<\/section>/);
const prog = html.match(/<section[^>]+id="screen-progress"[^>]*>([\s\S]*?)<\/section>/);
const saved = html.match(/<section[^>]+id="screen-saved-plans"[^>]*>([\s\S]*?)<\/section>/);

fs.writeFileSync('subs_content.txt', subs ? subs[1] : 'NOT FOUND');
fs.writeFileSync('prog_content.txt', prog ? prog[1] : 'NOT FOUND');
fs.writeFileSync('saved_content.txt', saved ? saved[1] : 'NOT FOUND');

console.log('subs length:', subs ? subs[1].length : 0);
console.log('prog length:', prog ? prog[1].length : 0);
console.log('saved length:', saved ? saved[1].length : 0);

// Also check computeLocalSubstitutes function 
const scripts = Array.from(html.matchAll(/<script([^>]*)>([\s\S]*?)<\/script>/g));
const mainScript = scripts.find(s => s[2].length > 10000);
if (mainScript) {
  const subsMatch = mainScript[2].match(/function computeLocalSubstitutes[\s\S]{0,600}/);
  console.log('\ncomputeLocalSubstitutes:', subsMatch ? subsMatch[0] : 'NOT FOUND');
  
  // Check switchScreen for M2 guard
  const switchMatch = mainScript[2].match(/function switchScreen[\s\S]{0,800}/);
  console.log('\nswitchScreen:', switchMatch ? switchMatch[0] : 'NOT FOUND');
}
