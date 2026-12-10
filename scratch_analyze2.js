const fs = require('fs');
const html = fs.readFileSync('C:/Users/HOME/OneDrive/Desktop/HomeFitPlanner/HomeFitPlanner.Web/wwwroot/index.html', 'utf8');
// Find all script tags
const scriptMatches = Array.from(html.matchAll(/<script([^>]*)>([\s\S]*?)<\/script>/g));
console.log('Number of script tags:', scriptMatches.length);
scriptMatches.forEach((m, i) => {
  console.log(`Script ${i}: attrs="${m[1]}", length=${m[2].length}, preview="${m[2].slice(0,100).replace(/\n/g,' ')}"`);
});

// Check for external script src
const srcMatches = Array.from(html.matchAll(/<script[^>]+src="([^"]+)"/g)).map(m => m[1]);
console.log('External scripts:', srcMatches);

// Check file size breakdown
console.log('Total HTML length:', html.length);

// Check what the screens look like (first 200 chars of each)
const screenMatches = Array.from(html.matchAll(/<section[^>]+id="screen-([^"]+)"[^>]*>([\s\S]{0,300})/g));
screenMatches.forEach(m => {
  console.log(`\nScreen: ${m[1]}\nPreview: ${m[2].replace(/\n/g,' ').slice(0,200)}`);
});
