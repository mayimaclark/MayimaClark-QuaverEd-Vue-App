<template>
  <div class="d-flex align-items-center mt-2 justify-content-center">
    <div class="mx-auto" v-if="loading">
      <img alt="Q logo" src="./icons/Q_Icon.png" class="align-middle rotate" />
      <div class="fs-5 font-monospace text-center"> QuaverEd, Inc. </div>
    </div>
    <!-- dedicated component for displaying top repo. only show if data has loaded -->
    <repository-table
      class="content"
      v-if="!loading && repositories != null && repositories.length > 0"
      :loading="loading"
      :repositories="repositories" />
  </div>
</template>
<script lang="js">
  import { defineComponent } from 'vue';
  import RepositoryTable from './repositories/RepositoryTable.vue';


  export default defineComponent({
    components: {
      RepositoryTable
    },
    data() {
      return {
        loading: false,
        repositories: null,
        viewDetailsOpen: false
      };
    },
    created() {
      // fetch the data when the view is created and the data is
      // already being observed
      this.fetchData();
    },
    watch: {
      // call again the method if the route changes
      '$route': 'fetchData'
    },
    methods: {
      fetchData() {
        this.loading = true;
        // grab the data from the api and set then update loading flag to display
        fetch('/api/Repo/top-repos', {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          }
        })
        .then(r => r.json())
        .then(data => {
          this.repositories = data;
          this.loading = false;
          return;
        });
      }
    },
  });
</script>
<style lang="scss" scoped>
.rotate {
  animation: rotation 3s linear infinite;
}
@keyframes rotation {
  from {
    transform: rotate3d(0, 1, 0, 0deg);
  }

  to {
    transform: rotate3d(0, 1, 0, 360deg);
  }
}
</style>
