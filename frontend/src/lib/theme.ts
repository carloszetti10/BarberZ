export const defaultPrimaryColor = "#163A66";

const hexColorRegex = /^#([0-9a-fA-F]{6})$/;

interface Rgb {
  r: number;
  g: number;
  b: number;
}

function hexToRgb(hex: string): Rgb | null {
  const match = hexColorRegex.exec(hex.trim());
  if (!match) return null;

  const value = match[1];
  return {
    r: parseInt(value.slice(0, 2), 16),
    g: parseInt(value.slice(2, 4), 16),
    b: parseInt(value.slice(4, 6), 16),
  };
}

function rgbToHex({ r, g, b }: Rgb): string {
  const clamp = (n: number) => Math.max(0, Math.min(255, Math.round(n)));
  return (
    "#" +
    [clamp(r), clamp(g), clamp(b)]
      .map((channel) => channel.toString(16).padStart(2, "0"))
      .join("")
      .toUpperCase()
  );
}

function mixColors(base: Rgb, target: Rgb, weight: number): Rgb {
  return {
    r: base.r * (1 - weight) + target.r * weight,
    g: base.g * (1 - weight) + target.g * weight,
    b: base.b * (1 - weight) + target.b * weight,
  };
}

function getContrastText(rgb: Rgb): string {
  // Luminância relativa WCAG para decidir texto claro ou escuro sobre a cor primária.
  const luminance = (0.299 * rgb.r + 0.587 * rgb.g + 0.114 * rgb.b) / 255;
  return luminance > 0.62 ? "#111827" : "#FFFFFF";
}

/**
 * Aplica a cor primária da empresa nas variáveis CSS do tema.
 * Quando não informada ou inválida, restaura o azul padrão (#163A66).
 */
export function applyPrimaryColor(corPrimaria?: string | null): string {
  const normalized =
    corPrimaria && hexColorRegex.test(corPrimaria.trim())
      ? corPrimaria.trim().toUpperCase()
      : defaultPrimaryColor;

  if (typeof document === "undefined") {
    return normalized;
  }

  const root = document.documentElement;
  const rgb = hexToRgb(normalized);
  if (!rgb) return defaultPrimaryColor;

  if (normalized === defaultPrimaryColor) {
    root.style.setProperty("--primary", "#163A66");
    root.style.setProperty("--on-primary", "#FFFFFF");
    root.style.setProperty("--primary-container", "#E6EEF8");
    root.style.setProperty("--on-primary-container", "#0F294A");
    root.style.setProperty("--topbar", "#0F2744");
    root.style.setProperty("--on-topbar", "#FFFFFF");
    root.style.setProperty("--topbar-muted", "#C4D4E6");
    return normalized;
  }

  const black: Rgb = { r: 0, g: 0, b: 0 };
  const white: Rgb = { r: 255, g: 255, b: 255 };

  const topbarRgb = mixColors(rgb, black, 0.28);
  const containerRgb = mixColors(rgb, white, 0.88);
  const onContainerRgb = mixColors(rgb, black, 0.25);
  const topbarMutedRgb = mixColors(rgb, white, 0.72);

  root.style.setProperty("--primary", normalized);
  root.style.setProperty("--on-primary", getContrastText(rgb));
  root.style.setProperty("--primary-container", rgbToHex(containerRgb));
  root.style.setProperty("--on-primary-container", rgbToHex(onContainerRgb));
  root.style.setProperty("--topbar", rgbToHex(topbarRgb));
  root.style.setProperty("--on-topbar", getContrastText(topbarRgb));
  root.style.setProperty("--topbar-muted", rgbToHex(topbarMutedRgb));

  return normalized;
}
