
## Questions

1. `OnInitializedAsync` runs when component is created the first time. `OnParametersSetAsync` runs again when parameters change

2. Because the page must render first before browser loads.

3. Singleton is shared for all users. If we put user data there, one person could see another persons state, which is not that desirable.

4. We have one place for API calls and URLs. Components stay simpler and we don't repeat same http setup.

5. NavLink has the current route and can mark active link in menu, while `<a>` just navigates without that.

6. It's a template slot. Parent component gives structure and child page fills what each row should look like.

7. It makes sense for browser things like clipboard or confirm dialog. 

8. It catches render crashes and shows fallback instead of breaking whole page. It should not handle API errors, those need normal messages for user.
