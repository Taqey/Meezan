if (typeof document !== 'undefined' && !document.getElementById('drawn')) {
  const sheet = document.createElement('style');
  sheet.id = 'drawn';
  sheet.textContent = '[data-drawn]::before{content:attr(data-drawn)}';
  document.head.append(sheet);
}

/** A character that is only seen: painted by the style sheet, so it is not part of the page's text. */
export const drawn = (character: string): object => ({ dataSet: { drawn: character } });
