window.jqLoader = {
    el: null,

    show() {
        if (this.el) return;

        if (!$('#jqLoaderCSS').length) {
            $('head').append(`
        <style id="jqLoaderCSS">
          #jqLoader-overlay {
            position: fixed; top:0; left:0; right:0; bottom:0;
            display:flex; align-items:center; justify-content:center;
            background: rgba(255,255,255,0.85);
            z-index: 2000;
          }
          #jqLoader-overlay svg {
            width: 84px; height: 84px;
          }
          #jqLoader-overlay .spinner-rotate {
            transform-origin: 50% 50%;
            animation: jqSpin 1.2s linear infinite;
          }
          #jqLoader-overlay .dash {
            stroke: var(--bs-primary, #0d6efd);
            stroke-width: 8;
            stroke-linecap: round;
            fill: none;
            stroke-dasharray: 0;
            stroke-dashoffset: 180;
            animation: jqDash 3s ease-in-out infinite;
          }
          @keyframes jqSpin { 100% { transform: rotate(360deg); } }
          @keyframes jqDash {
            0% { stroke-dashoffset: 160; }
            50% { stroke-dashoffset: 40;}
            100% { stroke-dashoffset: 160; }
          }
          .jqLoader-text {
            margin-top: 10px;
            text-align:center;
            font-size:.95rem;
            color:rgba(0,0,0,.75);
          }
        </style>
      `);
        }

        this.el = $(`
      <div id="jqLoader-overlay" role="status" aria-live="polite">
        <div style="text-align:center">
          <svg viewBox="0 0 64 64">
            <g class="spinner-rotate">
              <circle cx="32" cy="32" r="26"
                stroke="rgba(0,0,0,0.08)" stroke-width="8" fill="none"></circle>
              <path class="dash" d="M32 6a26 26 0 1 1-18.4 44.4"></path>
            </g>
          </svg>
         
        </div>
      </div>
    `).appendTo('body');
    },


    hide() {
        if (!this.el) return;
        this.el.remove();
        this.el = null;
    }
};
$(document).on({
    ajaxStart: function () {
        jqLoader.show();
    },
    ajaxStop: function () {
        setTimeout(() => {
            jqLoader.hide();
        }, 500); // wait 500ms before hiding
    },
    ajaxError: function () {
        setTimeout(() => {
            jqLoader.hide();
        }, 500); // wait 500ms before hiding
    },
    ajaxComplete: function () {
        setTimeout(() => {
            jqLoader.hide();
        }, 500); // wait 500ms before hiding
    }

});