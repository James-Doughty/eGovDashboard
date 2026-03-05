import { Renderer2, Inject, NgModule, Injectable, DOCUMENT } from '@angular/core';


@NgModule({
})
export class ScriptService {

  constructor(
    @Inject(DOCUMENT) private document: Document
  ) { }

  /**
   * Append the JS tag to the Document Body.
   * @param renderer The Angular Renderer
   * @param src The path to the script
   * @returns the script element
   */
  public loadJsScript(renderer: Renderer2, src: string): HTMLScriptElement {
    // Create a new script element
    const script = renderer.createElement('script');
    script.type = 'text/javascript';
    script.src = src;
    console.log('loadJsScript', src);
    // Append the script element to the document body
    renderer.appendChild(this.document.body, script);

    return script;
  }

  /**
   * Remove the provided JS script element and the associated reCAPTCHA badge.
   * @param renderer The Angular Renderer
   * @param element The script element to remove
   */
  public removeJsScript(renderer: Renderer2, element: HTMLScriptElement): void {
    // Find and remove the reCAPTCHA badge
    const badge = renderer.selectRootElement(".grecaptcha-badge");
    if (badge) {
      badge.remove();
    }

    // Remove the provided script element
    element.remove();
  }

}
