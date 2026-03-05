export class DynamicConfiguration {

  public mergeDefaults(primary: any, secondary: any): any {
    console.log('mergeDefaults', primary, secondary);
    for (const key in secondary) {
      if (secondary.hasOwnProperty(key)) {
        if (typeof secondary[key] === 'object' && primary[key] != undefined) {
          this.mergeDefaults(primary[key], secondary[key]);
        } else {
          if (primary !== undefined) {
            if (primary.hasOwnProperty(key) && primary[key].default !== undefined) {
              console.log('mergeDefaults', key, primary[key], secondary[key]);
              primary[key].default = secondary[key];
            }
          }
        }
      }
    }
    return primary;
  }


  public mergeLayouts(layout: any): any {
    // Base case: if layout is not an object, return the layout
    if (typeof layout !== 'object' ||
      layout === null) {
      return layout;
    }

    // Initialize the merged layout object
    const mergedLayout: any = {};

    // Iterate through each property in the layout
    for (const key in layout) {
      if (layout.hasOwnProperty(key)) {
        // If the property should be an object instead of a value
        if (typeof layout[key] === 'object' && !layout[key].hasOwnProperty('default')) {
          mergedLayout[key] = new Object();
          // If the property is an object, recursively merge its properties
          mergedLayout[key] = this.mergeLayouts(layout[key]);
        }
        else {
          // If the layout does not have the property
          mergedLayout[key] = layout[key].default;
        }
      }
    }

    // Return the merged layout
    return mergedLayout;
  }
}
