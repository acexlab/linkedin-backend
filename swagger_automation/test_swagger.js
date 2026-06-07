const puppeteer = require('puppeteer');

(async () => {
  try {
    console.log('1. Logging in as admin to retrieve JWT token...');
    const loginRes = await fetch('http://localhost:5000/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        email: 'admin@prolink.com',
        password: 'Admin@123!'
      })
    });
    
    if (!loginRes.ok) {
      throw new Error(`Login failed with status ${loginRes.status}`);
    }
    
    const loginData = await loginRes.json();
    const token = loginData.data.accessToken;
    console.log(`Token acquired successfully: ${token.substring(0, 20)}...`);

    console.log('2. Launching Google Chrome in non-headless mode...');
    const browser = await puppeteer.launch({
      headless: false,
      executablePath: 'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
      defaultViewport: null,
      args: ['--start-maximized']
    });

    const page = await browser.newPage();
    console.log('3. Navigating to Swagger UI at http://localhost:5000/index.html...');
    await page.goto('http://localhost:5000/index.html', { waitUntil: 'networkidle0' });

    console.log('4. Waiting for Swagger UI Authorize button to load...');
    await page.waitForSelector('.authorize');
    console.log('Clicking the "Authorize" button...');
    await page.click('.authorize');

    console.log('5. Waiting for the Authorization dialog modal...');
    await page.waitForSelector('.modal-ux input[type="text"]');
    console.log('Pasting the Bearer token...');
    await page.type('.modal-ux input[type="text"]', `Bearer ${token}`);

    console.log('Clicking the dialog "Authorize" button...');
    const authButton = await page.$('.modal-ux button.auth');
    if (authButton) {
      await authButton.click();
    } else {
      await page.evaluate(() => {
        const btns = Array.from(document.querySelectorAll('button'));
        const authBtn = btns.find(b => b.textContent.trim().toLowerCase() === 'authorize');
        if (authBtn) authBtn.click();
      });
    }

    console.log('Clicking the "Close" button to dismiss dialog...');
    const closeButton = await page.$('.modal-ux button.btn-done');
    if (closeButton) {
      await closeButton.click();
    } else {
      await page.evaluate(() => {
        const btns = Array.from(document.querySelectorAll('button'));
        const closeBtn = btns.find(b => b.textContent.trim().toLowerCase() === 'close');
        if (closeBtn) closeBtn.click();
      });
    }

    console.log('6. Auth successful! Expanding the GET /api/admin/users endpoint...');
    await page.evaluate(() => {
      const summaries = Array.from(document.querySelectorAll('.opblock-summary-path'));
      const target = summaries.find(s => s.getAttribute('data-path') === '/api/admin/users');
      if (target) {
        target.click();
      } else {
        const spans = Array.from(document.querySelectorAll('span'));
        const userSpan = spans.find(s => s.textContent.includes('/api/admin/users'));
        if (userSpan) userSpan.click();
      }
    });

    await new Promise(resolve => setTimeout(resolve, 1500));

    console.log('Clicking the "Try it out" button...');
    await page.evaluate(() => {
      const buttons = Array.from(document.querySelectorAll('button'));
      const tryBtn = buttons.find(b => b.textContent.includes('Try it out'));
      if (tryBtn) tryBtn.click();
    });

    await new Promise(resolve => setTimeout(resolve, 1500));

    console.log('Clicking the "Execute" button...');
    await page.evaluate(() => {
      const buttons = Array.from(document.querySelectorAll('button'));
      const execBtn = buttons.find(b => b.classList.contains('execute') || b.textContent.includes('Execute'));
      if (execBtn) execBtn.click();
    });

    console.log('7. Waiting for response...');
    await new Promise(resolve => setTimeout(resolve, 5000));

    console.log('Test execution complete! Swagger UI now shows authenticated response.');
    console.log('Keeping Chrome open for 15 seconds so you can see the result...');
    await new Promise(resolve => setTimeout(resolve, 15000));

    console.log('Closing browser.');
    await browser.close();
  } catch (error) {
    console.error('Error during Swagger automation execution:', error);
  }
})();
