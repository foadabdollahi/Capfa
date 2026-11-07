const labels = {
    DEFAULT: 'حروف لاتین و ارقام',
    PERSIAN: 'حروف فارسی',
    NUMBER: 'ارقام لاتین',
    NUMBER_FA: 'ارقام فارسی',
    NUMBER_AR: 'ارقام عربی',
    WORD: 'حروف کوچک و بزرگ لاتین',
    WORD_LOWER: 'حروف کوچک لاتین',
    WORD_UPPER: 'حروف بزرگ لاتین',
    WORD_NUMBER_LOWER: 'حروف کوچک و ارقام',
    WORD_NUMBER_UPPER: 'حروف بزرگ و ارقام',
    ARITHMETIC: 'محاسبات با ارقام لاتین',
    ARITHMETIC_FA: 'محاسبات با ارقام فارسی'
};
const fonts = ['Vazirmatn', 'Lalezar'];
const textBold = document.getElementById('text-bold');

function generate() {
    const version = Date.now();
    const rows = Object.entries(labels).map(([type, label]) => {
        const row = document.createElement('tr');
        const head = document.createElement('th');
        head.scope = 'row';
        head.textContent = label;
        row.append(head);
        for (const font of fonts) {
            const img = new Image(150, 48);
            img.alt = label;
            img.src = 'captcha/dynamic?' + new URLSearchParams({
                id: type + '-' + font, type, font, textBold: textBold.checked, t: version
            });
            img.onerror = () => img.replaceWith(Object.assign(document.createElement('span'),
                { role: 'status', textContent: 'بارگذاری ناموفق' }));
            const cell = document.createElement('td');
            cell.append(img);
            row.append(cell);
        }
        return row;
    });
    document.getElementById('captchas').replaceChildren(...rows);
}

textBold.addEventListener('change', generate);
document.getElementById('regenerate').addEventListener('click', generate);
generate();
